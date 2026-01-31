using Unity.Netcode;

namespace ExPresSXR.Multiplayer.InGame.ExhibitionDisplay
{
    public class ExhibitionDisplaySynchronizer : NetworkBehaviour
    {
        public NetworkVariable<bool> display = new NetworkVariable<bool>(false);

        /// <summary>
        /// Initializes the object at spawn
        /// </summary>
        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (!IsServer && GetComponent<ExhibitionDisplayMultiplayer>() != null)
            {
                GetComponent<ExhibitionDisplayMultiplayer>().DisplayInfoContents(display.Value);

                display.OnValueChanged += (oldValue, newValue) =>
                {
                    GetComponent<ExhibitionDisplayMultiplayer>().DisplayInfoContents(display.Value);
                };
            }
        }
    }
}