using ExPresSXR.Rig;
using Unity.Netcode;
using Unity.XR.CoreUtils;
using UnityEngine;

namespace ExPresSXR.Multiplayer.Avatar
{
    public class MultiplayerAvatar : NetworkBehaviour
    {
        /// <summary>
        /// The avatar models root transform
        /// </summary>
        public Transform root;

        /// <summary>
        /// The avatar models head transform
        /// </summary>
        public Transform head;

        /// <summary>
        /// The avatar models left hand transform
        /// </summary>
        public Transform leftHand;

        /// <summary>
        /// The avatar models right hand transform
        /// </summary>
        public Transform rightHand;

        /// <summary>
        /// The meshes the avatar should disable for owner
        /// </summary>
        public Renderer[] meshesToDisable;

        /// <summary>
        /// Disables the Owner model at spawn
        /// </summary>
        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                DontDestroyOnLoad(gameObject);
            }
            if (!IsOwner) return;
            ChangeVisibility(false);
        }

        public override void OnNetworkDespawn()
        {
            Destroy(gameObject);
        }

        void Update()
        {
            if (!IsOwner) return;
            XROrigin origin = Object.FindFirstObjectByType<XROrigin>();

            if(origin != null){

                root.position = origin.Origin.transform.position;
                root.rotation = origin.Origin.transform.rotation;

                head.position = origin.Camera.transform.position;
                head.rotation = origin.Camera.transform.rotation;

                
                ExPresSXRRig rig = origin.GetComponent<ExPresSXRRig>();
                if (rig != null)
                {
                    
                    leftHand.position = rig.leftHandController.transform.position;
                    leftHand.rotation = rig.leftHandController.transform.rotation * Quaternion.Euler(0, 0, 90);

                    rightHand.position = rig.rightHandController.transform.position;
                    rightHand.rotation = rig.rightHandController.transform.rotation * Quaternion.Euler(0, 0, -90);
                }
            }
        }

        public void ChangeVisibility(bool visible)
        {
            foreach (var item in meshesToDisable)
            {
                item.enabled = visible;
            }
        }
    }
}
