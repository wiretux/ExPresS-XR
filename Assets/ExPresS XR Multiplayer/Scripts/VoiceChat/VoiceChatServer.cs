using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Adrenak.BRW;
using Adrenak.UniVoice;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.VoiceChat
{
    public class VoiceChatServer : IAudioServer<int>
    {
        const string TAG = "[NGOServer]";
        public event Action OnServerStart;
        public event Action OnServerStop;
        public event Action OnClientVoiceSettingsUpdated;
        public List<int> ClientIDs { get; private set; }
        public Dictionary<int, ulong> ClientIDsNGO { get; private set; }
        private Queue<int> recycledIds;

        private int nextId = 0;

        public Dictionary<int, VoiceSettings> ClientVoiceSettings { get; private set; }

        public VoiceChatServer()
        {
            ClientIDs = new List<int>();
            ClientVoiceSettings = new Dictionary<int, VoiceSettings>();

            ClientIDsNGO = new Dictionary<int, ulong>();
            recycledIds = new Queue<int>();

            //Start and Stoped
            NetworkManager.Singleton.OnServerStarted += () => OnModeChanged(true);
            NetworkManager.Singleton.OnServerStopped += (bool crashed) => OnModeChanged(false);

            //Register of OnReceivedMessage
            VoiceChat.Singelton.RPCS.OnServerReceivedVoiceMessageData += OnReceivedMessage;

            VoiceChat.Singelton.RPCS.OnClientWantsJoinVoiceChat += OnServerConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnServerDisconnected;

        }

        void OnModeChanged(bool serverIsRunning)
        {
            if (serverIsRunning)
            {
                OnServerStart?.Invoke();
            }
            else
            {
                ClientIDs.Clear();
                ClientVoiceSettings.Clear();
                OnServerStop?.Invoke();
            }
        }

        public void Dispose()
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnServerConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnServerDisconnected;
        }

        void OnReceivedMessage(ulong senderID, byte[] data)
        {
            BytesReader reader = new BytesReader(data);
            var tag = reader.ReadString();
            int clientId = reader.ReadInt();

            //Check if SenderID is the submitted id
            if (senderID != ClientIDsNGO[clientId]) return;

            if (tag.Equals(VoiceChatTags.AUDIO_FRAME))
            {
                /*if(senderID==1)
                    Debug.Log("Got a message");*/
                // We start with all the peers except the one that's
                // sent the audio 
                var peersToForwardAudioTo = ClientIDs
                    .Where(x => x != clientId);

                // Consider the voice settings of the sender to see who
                // the sender doesn't want to send audio to
                if (ClientVoiceSettings.TryGetValue(clientId, out var senderSettings))
                {
                    // If the client sending the audio has deafened everyone
                    // to their audio, we simply return
                    if (senderSettings.deafenAll)
                        return;

                    // Else, we remove all the peers that the sender has
                    // deafened themselves to
                    peersToForwardAudioTo = peersToForwardAudioTo
                        .Where(x => !senderSettings.deafenedPeers.Contains(x));
                }

                // We iterate through each recipient peer that the sender wants to send
                // audio to, checking if they have muted the sender in which case
                // we skip that recipient
                List<int> sendClients = new();
                foreach (var receiver in peersToForwardAudioTo)
                {
                    if (ClientVoiceSettings.TryGetValue(receiver, out var receiverSettings))
                    {
                        if (receiverSettings.muteAll)
                            continue;
                        if (receiverSettings.mutedPeers.Contains(clientId))
                            continue;
                    }
                    sendClients.Add(receiver);
                }
                SendToClient(sendClients.ToArray(), data, false);
            }
            else if (tag.Equals(VoiceChatTags.VOICE_SETTINGS))
            {
                // We create the VoiceSettings object by reading from the reader
                // and update the peer voice settings map
                var muteAll = reader.ReadInt() == 1 ? true : false;
                var mutedPeers = reader.ReadIntArray().ToList();
                var deafenAll = reader.ReadInt() == 1 ? true : false;
                var deafenedPeers = reader.ReadIntArray().ToList();
                var voiceSettings = new VoiceSettings
                {
                    muteAll = muteAll,
                    mutedPeers = mutedPeers,
                    deafenAll = deafenAll,
                    deafenedPeers = deafenedPeers
                };
                if (ClientVoiceSettings.ContainsKey(clientId))
                    ClientVoiceSettings[clientId] = voiceSettings;
                else
                    ClientVoiceSettings.Add(clientId, voiceSettings);
                OnClientVoiceSettingsUpdated?.Invoke();
            }
        }

        void OnServerConnected(ulong NGOconnId)
        {
            Debug.Log($"Client {NGOconnId} tries to connect");
            Debug.Log($"Client connected: {NGOconnId}");
            //Maybe check that not too many clients connect here
            int connId = (recycledIds.Count > 0) ? recycledIds.Dequeue() : nextId++;
            ClientIDsNGO.Add(connId, NGOconnId);
            Debug.unityLogger.Log(LogType.Log, TAG, $"Connected Client {NGOconnId} with {connId} to the voice chat");
            ClientIDs.Add(connId);

            var otherPeerIDs = ClientIDs
                        .Where(x => x != connId)
                        .ToArray();

            var newClientPacket = new BytesWriter()
                .WriteString(VoiceChatTags.PEER_INIT)
                .WriteInt(connId)
                .WriteIntArray(otherPeerIDs);

            // We initialize the new client/peer with some delay. A delay here MAY not be
            // required but I faced some issues with immediate initialization earlier.
            SendToClientDelayed(new int[] { connId }, newClientPacket.Bytes, 100);

            //If there are no other clients we don't need to build a newPeerNotifyPacked
            if (otherPeerIDs.Length == 0) return;

            //Send Notification to the other peers that the new peer has joined the voice chat
            string peerListString = string.Join(", ", otherPeerIDs);
            Debug.unityLogger.Log(LogType.Log, TAG,
                $"Initializing new client with ID {connId} and peer list {peerListString}");

            var newPeerNotifyPacked = new BytesWriter()
                        .WriteString(VoiceChatTags.PEER_JOINED)
                        .WriteInt(connId);
            Debug.unityLogger.Log(
                LogType.Log, TAG,
                $"Notified {peerListString} about new client {connId}");

            SendToClient(otherPeerIDs, newPeerNotifyPacked.Bytes, true);
        }

        void OnServerDisconnected(ulong senderId)
        {
            //Check if the client was connected to the voice chat and if yes delete him
            int connId = -1;
            foreach (var kvp in ClientIDsNGO)
            {
                if (kvp.Value == senderId)
                {
                    connId = kvp.Key;
                    break;
                }
            }
            if (connId == -1) return;
            ClientIDsNGO.Remove(connId);
            ClientIDs.Remove(connId);
            Debug.unityLogger.Log(LogType.Log, TAG,
                $"Client {connId} disconnected");

            // Notify all remaining peers that a peer has left 
            var otherPeerIDs = ClientIDs
                        .Where(x => x != connId)
                        .ToArray();
            string peerListString = string.Join(", ", otherPeerIDs);
            var packet = new BytesWriter()
                    .WriteString(VoiceChatTags.PEER_LEFT)
                    .WriteInt(connId);
            Debug.unityLogger.Log(LogType.Log, TAG,
                    $"Notified client {peerListString} about {connId} leaving");
            SendToClient(otherPeerIDs, packet.Bytes, true);

            //Flag the id to be reused again
            recycledIds.Append(connId);
        }

        async void SendToClientDelayed(int[] peerIDs, byte[] bytes, int delayMS)
        {
            await Task.Delay(delayMS);
            var rpcParams = new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = Array.ConvertAll(peerIDs, id => ClientIDsNGO[id])
                }
            };
            VoiceChat.Singelton.RPCS.VoiceMessageDataClientRpc(bytes, rpcParams);
        }

        void SendToClient(int[] peerIDs, byte[] bytes, bool reliable)
        {
            var rpcParams = new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = Array.ConvertAll(peerIDs, id => ClientIDsNGO[id])
                }
            };
            if (reliable)
                VoiceChat.Singelton.RPCS.VoiceMessageDataClientRpc(bytes, rpcParams);
            else
                VoiceChat.Singelton.RPCS.UVoiceMessageDataClientRpc(bytes, rpcParams);
        }
    }
}