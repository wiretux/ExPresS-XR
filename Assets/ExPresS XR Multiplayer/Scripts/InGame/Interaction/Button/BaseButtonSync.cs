using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.Interaction
{
    [RequireComponent(typeof(BaseButtonExtention))]
    [RequireComponent(typeof(NetworkObject))]
    public class BaseButtonSync : NetworkBehaviour
    {
        private NetworkVariable<bool> pressed = new NetworkVariable<bool>(false);
        private NetworkVariable<bool> inputDisabled = new NetworkVariable<bool>(false);
        bool isInitiator = false;

        private BaseButtonExtention basebutton;

        /// <summary>
        /// When the network has synchronized then setup the network button
        /// </summary>
        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            basebutton = GetComponent<BaseButtonExtention>();

            if (IsServer)
            {
                // Setup inital states on the Server
                inputDisabled.Value = basebutton.inputDisabled;
                pressed.Value = basebutton.pressed;
            }
            else
            {
                // Sync the inital button state on the Client
                if (basebutton.inputDisabled != inputDisabled.Value)
                {
                    basebutton.inputDisabled = inputDisabled.Value;
                }

                // During the first sync no sounds should be played
                if (basebutton.toggleMode)
                {
                    basebutton.enableSound = false;
                    if (basebutton.pressed != pressed.Value)
                    {
                        if (pressed.Value)
                        {
                            basebutton.SetPressed();
                        }
                        else
                        {
                            basebutton.SetReleased();
                        }
                    }
                    basebutton.enableSound = true;
                }

            }

            // Register all relevant button events to snyc them
            basebutton.OnInputDisabled.AddListener(SyncInputDisabled);
            basebutton.OnInputEnabled.AddListener(SyncInputDisabled);
            basebutton.OnPressed.AddListener(SyncPressed);
            basebutton.OnTogglePressed.AddListener(SyncPressed);
            basebutton.OnToggleReleased.AddListener(SyncPressed);

            // Setup Sync
            inputDisabled.OnValueChanged += (oldValue, newValue) =>
            {
                if (newValue == basebutton.inputDisabled) return;
                basebutton.OnInputDisabled.RemoveListener(SyncInputDisabled);
                basebutton.inputDisabled = newValue;
                basebutton.OnInputDisabled.AddListener(SyncInputDisabled);
            };
            pressed.OnValueChanged += (oldValue, newValue) =>
            {
                //Debug.Log("The button is now: " + newValue);
                if (basebutton.toggleMode)
                {
                    if (newValue == basebutton.pressed) return;
                    basebutton.OnTogglePressed.RemoveListener(SyncPressed);
                    basebutton.OnToggleReleased.RemoveListener(SyncPressed);
                    if (newValue)
                    {
                        basebutton.SetPressed();
                    }
                    else
                    {
                        basebutton.SetReleased();
                    }
                    basebutton.OnTogglePressed.AddListener(SyncPressed);
                    basebutton.OnToggleReleased.AddListener(SyncPressed);
                }
                else
                {
                    if (newValue == true)
                    {
                        // We don't want to fire the event twice on the client
                        if (!isInitiator)
                        {
                            basebutton.OnPressed.RemoveListener(SyncPressed);
                            basebutton.OnPressed.Invoke();
                            basebutton.OnPressed.AddListener(SyncPressed);
                        }
                        else
                        {
                            isInitiator = false;
                        }
                        
                        if (IsServer)
                        {
                            pressed.Value = false;
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Synchronizes the Disabled events
        /// </summary>
        private void SyncInputDisabled()
        {
            if (inputDisabled.Value == basebutton.inputDisabled) return;
            if (IsServer)
            {
                inputDisabled.Value = basebutton.inputDisabled;
            }
            else
            {
                SetInputDisabledServerRpc(basebutton.inputDisabled);
            }
        }

        /// <summary>
        /// Synchronizes the Button press, OnTogglePressed and OnToggleReleased Events
        /// </summary>
        private void SyncPressed()
        {
            if (basebutton.toggleMode)
            {
                if (pressed.Value == basebutton.pressed) return;
                if (IsServer)
                {
                    pressed.Value = basebutton.pressed;
                }
                else
                {
                    SetPressedServerRpc(basebutton.pressed);
                }
            }
            else
            {
                isInitiator = true;
                if (IsServer)
                {
                    pressed.Value = true;
                }else{
                    SetPressedServerRpc(true);
                }
            }
        }

        // RPCS to Sync the Variables to the Server
        /// <summary>
        /// Synchronizes inputDisabled from the Client to the Server 
        /// </summary>
        /// <param name="newValue">The new inputDisabled value the Client wants to set ond the Server </param>
        [ServerRpc(RequireOwnership = false)]
        public void SetInputDisabledServerRpc(bool newValue)
        {
            inputDisabled.Value = newValue;
        }

        /// <summary>
        /// Synchronizes pressed from the Client to the Server 
        /// </summary>
        /// <param name="newValue">The new pressed value the Client wants to set ond the Server</param>
        [ServerRpc(RequireOwnership = false)]
        public void SetPressedServerRpc(bool newValue)
        {
            pressed.Value = newValue;
        }
    }
}
