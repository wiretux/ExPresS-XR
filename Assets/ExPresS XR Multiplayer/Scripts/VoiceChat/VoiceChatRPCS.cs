using System;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.VoiceChat
{
    public class VoiceChatRPCS : NetworkBehaviour
    {
        public event Action<ulong, Byte[]> OnServerReceivedVoiceMessageData;

        [ServerRpc(RequireOwnership = false)]
        public void VoiceMessageDataServerRpc(Byte[] data, ServerRpcParams rpcParams = default)
        {
            OnServerReceivedVoiceMessageData?.Invoke(rpcParams.Receive.SenderClientId, data);
        }

        [ServerRpc(RequireOwnership = false, Delivery = RpcDelivery.Unreliable)]
        public void UVoiceMessageDataServerRpc(Byte[] data, ServerRpcParams rpcParams = default)
        {
            OnServerReceivedVoiceMessageData?.Invoke(rpcParams.Receive.SenderClientId, data);
        }

        public event Action<ulong> OnClientWantsJoinVoiceChat;
        [ServerRpc(RequireOwnership = false)]
        public void joinVoiceChatServerRpc(ServerRpcParams rpcParams = default)
        {
            OnClientWantsJoinVoiceChat?.Invoke(rpcParams.Receive.SenderClientId);
        }

        public event Action<Byte[]> OnClientReceivedVoiceMessageData;

        [ClientRpc]
        public void VoiceMessageDataClientRpc(Byte[] data, ClientRpcParams rpcParams = default)
        {
            //Debug.Log("recieved");
            OnClientReceivedVoiceMessageData?.Invoke(data);
        }

        [ClientRpc(Delivery = RpcDelivery.Unreliable)]
        public void UVoiceMessageDataClientRpc(Byte[] data, ClientRpcParams rpcParams = default)
        {
            OnClientReceivedVoiceMessageData?.Invoke(data);
        }
    }
}