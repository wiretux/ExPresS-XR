using System.Collections;
using ExPresSXR.Multiplayer.NetworkInteractale;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace ExPresSXR.Multiplayer.InGame.Interaction
{
    public class PutBackSocketInteractorNetwork : ExPresSXR.Interaction.PutBackSocketInteractor
    {
        public override void UpdatePutBackObject()
        {
            if(NetworkManager.Singleton != null && NetworkManager.Singleton.IsClient)
            {
                //TODO Set it to the server object
                //_putBackInstance
                return;
            }
            base.UpdatePutBackObject();
            //Spawn it on runtime if needed
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer &&
                putBackObjectInstance.GetComponent<NetworkObject>() != null)
            {
                putBackObjectInstance.GetComponent<NetworkObject>().Spawn();
            }
#if UNITY_EDITOR
            if (putBackObjectInstance.GetComponent<NetworkObject>() != null)
            {
                DestroyImmediate(putBackObjectInstance.GetComponent<NetworkObject>());
                putBackObjectInstance.AddComponent<NetworkObject>();
            }
#endif
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            // Check if network is active
            if (NetworkManager.Singleton == null || putBackInteractable == null)
            {
                return;
            }

            putBackInteractable.selectExited.RemoveListener(StartPutBackTimer);

            var putBackInteractableNetwork = putBackInteractable.GetComponent<NetworkBaseInteractable>();

            // relinquishOwnershipTime should net exceed putBackTime
            // because the client need to give the ownership back 
            if (putBackInteractableNetwork.relinquishOwnershipTime > putBackTime)
            {
                putBackInteractableNetwork.relinquishOwnershipTime = putBackTime;
            }

            if (NetworkManager.Singleton.IsServer)
            {
                putBackInteractableNetwork.SelectNetworkedEventServer.AddListener(HandleSelectEvent);
                putBackInteractableNetwork.HoverNetworkedEventAll.AddListener(Hover);
            }
            else
            {
                putBackInteractable.selectEntered.RemoveListener(ResetPutBackTimer);

                // Ensures the object is not getting grabed into the socket on the client at spawn
                StartCoroutine(InitalizeSocket());
            }
        }

        private void HandleSelectEvent(bool pickedUp)
        {
            if (pickedUp)
            {
                var args = new SelectEnterEventArgs
                {
                    interactorObject = putBackInteractable.firstInteractorSelecting,
                    interactableObject = putBackInteractable
                };
                ResetPutBackTimer(args);
            }
            else
            {
                //if the object is still beeing held we don't reset it
                if (putBackInteractable.isSelected)
                {
                    return;
                }

                var args = new SelectExitEventArgs
                {
                    interactorObject = putBackInteractable.firstInteractorSelecting,
                    interactableObject = putBackInteractable
                };
                StartPutBackTimer(args);
            }
        }
        
        IEnumerator InitalizeSocket()
        {
            socketActive = false;
            yield return new WaitForSeconds(0.5f);
            socketActive = true;
        }

        protected void Hover(bool value)
        {
            //Debug.Log("Hover: " + value);
        }
    }
}