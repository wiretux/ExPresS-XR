using Unity.Netcode.Components;

namespace ExPresSXR.Multiplayer.NetworkInteractale
{
    public class ClientNetworkAnimator : NetworkAnimator
    {
        protected override bool OnIsServerAuthoritative()
        {
            return false;
        }
    }
}
