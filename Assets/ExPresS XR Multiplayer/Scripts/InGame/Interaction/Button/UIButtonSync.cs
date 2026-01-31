using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(NetworkObject))]
public class UIButtonSync : NetworkBehaviour
{
    public UnityEvent OnSyncButtonClickedEvent;
    private Button button;

    public override void OnNetworkSpawn()
    {
        //On a dedicated Server we have no button
        if (!IsClient)
        {
            return;
        }

        button = GetComponent<Button>();
        button.onClick.AddListener(PressedButton);
    }

    private void PressedButton()
    {
        PressedUiButtonServerRpc();
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void PressedUiButtonServerRpc()
    {
        OnSyncButtonClickedEvent.Invoke();
    }
}
