using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Adrenak.BRW;
using Adrenak.UniVoice;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.VoiceChat
{
    public class VoiceChatClient : IAudioClient<int>
    {
        const string TAG = "[NGOClient]";
        public int ID { get; private set; } = -1;
        public List<int> PeerIDs { get; private set; }
        public VoiceSettings YourVoiceSettings { get; private set; }

        public event Action<int, List<int>> OnJoined;
        public event Action OnLeft;
        public event Action<int> OnPeerJoined;
        public event Action<int> OnPeerLeft;
        public event Action<int, AudioFrame> OnReceivedPeerAudioFrame;

        public VoiceChatClient()
        {
            PeerIDs = new List<int>();
            YourVoiceSettings = new VoiceSettings();

            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

            //OnClientConnected(NetworkManager.Singleton.LocalClientId);
            //Join the voicechat automatically
            JoinVoiceChat();
        }

        public void Dispose()
        {
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }

        /*void OnClientConnected(ulong clientId)
        {
            if (clientId == NetworkManager.Singleton.LocalClientId)
            {
                VoiceChat.Singelton.RPCS.OnClientReceivedVoiceMessageData += OnReceivedMessage;
                VoiceChat.Singelton.RPCS.joinVoiceChatServerRpc();
            }
        }*/

        void JoinVoiceChat()
        {
            VoiceChat.Singelton.RPCS.OnClientReceivedVoiceMessageData += OnReceivedMessage;
            VoiceChat.Singelton.RPCS.joinVoiceChatServerRpc();
        }

        void OnClientDisconnected(ulong clientId)
        {
            if (clientId == NetworkManager.Singleton.LocalClientId)
            {
                VoiceChat.Singelton.RPCS.OnClientReceivedVoiceMessageData -= OnReceivedMessage;
                YourVoiceSettings = new VoiceSettings();
                var oldPeerIds = PeerIDs;
                PeerIDs.Clear();
                ID = -1;
                foreach (var peerId in oldPeerIds)
                    OnPeerLeft?.Invoke(peerId);
                OnLeft?.Invoke();
            }
        }

        void OnReceivedMessage(byte[] msg)
        {
            BytesReader reader = new BytesReader(msg);
            string tag = reader.ReadString();
            switch (tag)
            {
                case VoiceChatTags.PEER_INIT:
                    ID = reader.ReadInt();
                    OnJoined?.Invoke(ID, PeerIDs);
                    PeerIDs = reader.ReadIntArray().ToList();
                    foreach (int peerId in PeerIDs)
                        OnPeerJoined?.Invoke(peerId);
                    break;
                case VoiceChatTags.PEER_JOINED:
                    var newPeerID = reader.ReadInt();
                    if (!PeerIDs.Contains(newPeerID))
                    {
                        Debug.unityLogger.Log(LogType.Log, TAG,
                            $"Peer {newPeerID} has joined");
                        PeerIDs.Add(newPeerID);
                        OnPeerJoined?.Invoke(newPeerID);
                    }
                    break;
                case VoiceChatTags.PEER_LEFT:
                    var leftPeerID = reader.ReadInt();
                    if (PeerIDs.Contains(leftPeerID))
                    {
                        Debug.unityLogger.Log(LogType.Log, TAG,
                            $"Peer {leftPeerID} has left");
                        PeerIDs.Remove(leftPeerID);
                        OnPeerLeft?.Invoke(leftPeerID);
                    }
                    break;
                case VoiceChatTags.AUDIO_FRAME:
                    var sender = reader.ReadInt();
                    //Debug.Log($"recieved audio from {sender}");
                    if (sender == ID || !PeerIDs.Contains(sender))
                        return;
                    var frame = new AudioFrame
                    {
                        timestamp = reader.ReadLong(),
                        frequency = reader.ReadInt(),
                        channelCount = reader.ReadInt(),
                        samples = reader.ReadByteArray()
                    };
                    OnReceivedPeerAudioFrame?.Invoke(sender, frame);
                    break;
            }

        }

        // Sends an audio frame captured on this client to the server
        public void SendAudioFrame(AudioFrame frame)
        {
            if (ID == -1)
                return;
            //Debug.Log($"send data from {ID}");
            BytesWriter writer = new BytesWriter();
            writer.WriteString(VoiceChatTags.AUDIO_FRAME);
            writer.WriteInt(ID);
            writer.WriteLong(frame.timestamp);
            writer.WriteInt(frame.frequency);
            writer.WriteInt(frame.channelCount);
            writer.WriteByteArray(frame.samples);
            byte[] data = writer.Bytes;
            VoiceChat.Singelton.RPCS.UVoiceMessageDataServerRpc(data);
        }


        // Updates the server with the voice settings of this client
        public void SubmitVoiceSettings()
        {
            if (ID == -1)
                return;
            var writer = new BytesWriter();
            writer.WriteString(VoiceChatTags.VOICE_SETTINGS);
            writer.WriteInt(YourVoiceSettings.muteAll ? 1 : 0);
            writer.WriteIntArray(YourVoiceSettings.mutedPeers.ToArray());
            writer.WriteInt(YourVoiceSettings.deafenAll ? 1 : 0);
            writer.WriteIntArray(YourVoiceSettings.deafenedPeers.ToArray());
            byte[] data = writer.Bytes;
            VoiceChat.Singelton.RPCS.VoiceMessageDataServerRpc(data);
        }

    }
}