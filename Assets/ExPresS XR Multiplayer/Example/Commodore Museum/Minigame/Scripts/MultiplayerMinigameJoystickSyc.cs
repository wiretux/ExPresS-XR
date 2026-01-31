using Unity.Netcode;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;

namespace ExPresSXR.Multiplayer.Demo.MiniGame
{
    public class MultiplayerMinigameJoystickSync : NetworkBehaviour, IXRHoverFilter, IXRSelectFilter
    {
        public NetworkVariable<Vector3> pos = new NetworkVariable<Vector3>();
        public NetworkVariable<ulong> ownerId = new NetworkVariable<ulong>();
        private bool active = true;

        public bool canProcess => isActiveAndEnabled;

        void Start()
        {
            XRBaseInteractable m_BaseInteractable = GetComponent<XRBaseInteractable>();
            m_BaseInteractable.selectFilters.Add(this);
            m_BaseInteractable.hoverFilters.Add(this);
        }

        void updateSource(Vector3 previousValue, Vector3 newValue)
        {
            MultiplayerMinigameJoystick tabCont = GetComponent<MultiplayerMinigameJoystick>();
            if (tabCont != null)
            {
                tabCont.OrientationSource = newValue;
            }
        }

        void updateOwner(Vector3 previousValue, Vector3 newValue)
        {
            MultiplayerMinigameJoystick tabCont = GetComponent<MultiplayerMinigameJoystick>();
            if (tabCont != null)
            {
                tabCont.OrientationSource = newValue;
            }
        }

        public override void OnNetworkSpawn()
        {
            pos.OnValueChanged += updateSource;

            //Manual Sync if the Sync was missed
            updateSource(Vector3.zero, pos.Value);
        }

        public void EndGame()
        {
            active = false;
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        public bool Process(IXRHoverInteractor interactor, IXRHoverInteractable interactable)
        {
            return ownerId.Value == NetworkManager.Singleton.LocalClientId && active;
        }

        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable)
        {
            return ownerId.Value == NetworkManager.Singleton.LocalClientId && active;
        }
    }
}