using Unity.Netcode.Components;
using UnityEngine;

namespace ExPresSXR.Multiplayer.NetworkInteractale
{
    [DisallowMultipleComponent]
    public class ClientNetworkTransform : NetworkTransform
    {
        protected override bool OnIsServerAuthoritative()
        {
            return false;
        }
    }
}
