using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace ExPresSXR.Multiplayer.UI.Menu{
    public class MultiplayerConnectionPrompt : MonoBehaviour
    {
        [SerializeField]
        public TextMeshProUGUI text;
        
        void OnEnable()
        {
            if(NetworkManager.Singleton != null && NetworkManager.Singleton.GetComponent<UnityTransport>() != null){
                string address = NetworkManager.Singleton.GetComponent<UnityTransport>().ConnectionData.Address;
                text.SetText($"Do you really want to connect to {address} ?");
            }
        }
    }
}
