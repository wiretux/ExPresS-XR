using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.ExhibitionDisplay{
    public class ExhibitionDisplayMultiplayer : Presentation.ExhibitionDisplay
    {
        private ExhibitionDisplaySynchronizer _synchronizer;
        public ExhibitionDisplaySynchronizer synchronizer
        {
            get => _synchronizer;
            set => _synchronizer = value;
        }

        public void Start()
        {
            synchronizer = GetComponent<ExhibitionDisplaySynchronizer>();
        }

        protected override void Awake()
        {
            base.Awake();

            if (NetworkManager.Singleton != null)
            {
                //The ui button does not exist on the External Server so we replace the event
                if (uiShowInfoButton != null)
                {
                    uiShowInfoButton.onClick.RemoveListener(OnUiShowInfoButtonPressed);

                    UIButtonSync buttonSync = uiShowInfoButton.GetComponent<UIButtonSync>();
                    if(NetworkManager.Singleton.IsServer && buttonSync != null)
                    {
                        buttonSync.OnSyncButtonClickedEvent.AddListener(OnUiShowInfoButtonPressed);
                    }
                }

                if (NetworkManager.Singleton.IsServer)
                {
                    return;
                }

                //We don't need the onClick events on the Client because the server handels it
                if (worldShowInfoButton != null)
                {
                    worldShowInfoButton.OnPressed.RemoveListener(OnWorldShowInfoButtonPressed);

                    worldShowInfoButton.OnTogglePressed.RemoveListener(ShowInfo);
                    worldShowInfoButton.OnToggleReleased.RemoveListener(HideInfo);
                }
            }
        }

        public override void DisplayInfoContents(bool display)
        {
            if(NetworkManager.Singleton != null){
                if (NetworkManager.Singleton.IsServer)
                {
                    if (synchronizer != null)
                    {
                        synchronizer.display.Value = display;
                        base.DisplayInfoContents(display);
                    }
                }
                else
                {
                    base.DisplayInfoContents(display);
                }
            }
        }
    }
}
