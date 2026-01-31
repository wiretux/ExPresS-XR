using ExPresSXR.Multiplayer.NetworkInteractale;
using UnityEngine;

namespace ExPresSXR.Multiplayer.Avatar
{
    [RequireComponent(typeof(Animator))]
    public class NetworkHandAnimator : ExPresSXR.Rig.SingleHandGripAnimator
    {
        protected override void Update()
        {
            if (!GetComponent<ClientNetworkTransform>().IsOwner) return;
            base.Update();
        }
    }
}
