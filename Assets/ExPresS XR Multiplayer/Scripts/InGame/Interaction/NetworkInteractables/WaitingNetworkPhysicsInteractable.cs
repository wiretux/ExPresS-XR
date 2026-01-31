using System.Collections;
using UnityEngine;

namespace ExPresSXR.Multiplayer.NetworkInteractale
{
    public class WaitingNetworkPhysicsInteractable : NetworkBaseInteractable
    {
        Coroutine waitingTimeout;

        private float waitTime = 2f;

        protected override void OnIsInteractingChanged(bool oldValue, bool newValue)
        {
            base.OnIsInteractingChanged(oldValue, newValue);
            //If new Value is False it got droped
            if (!newValue)
            {
                waitingTimeout = StartCoroutine(Waiting());
            }
            else if (waitingTimeout != null)
            {
                //We unfreeze the object when it is picked up again
                StopCoroutine(waitingTimeout);
                GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
            }
        }

        public IEnumerator Waiting()
        {
            //Store Values
            Rigidbody rb = GetComponent<Rigidbody>();

            //freeze
            rb.constraints = RigidbodyConstraints.FreezeAll;

            yield return new WaitForSeconds(waitTime);

            //unfreeze
            rb.constraints = RigidbodyConstraints.None;
        }

        private void OnTransformParentChanged()
        {
        // We only care about this if it's happening on a Client, 
        // since that's what triggers the Netcode exception.
        bool isServer = Unity.Netcode.NetworkManager.Singleton != null && 
                        Unity.Netcode.NetworkManager.Singleton.IsServer;

        if (true)
        {
            /*Debug.Log($"<color=orange><b>[Reparent Detected]</b></color> {name} was just moved!\n" +
                      $"New Parent: {(transform.parent != null ? transform.parent.name : "None")}\n" +
                      $"<b>Stack Trace:</b>\n{System.Environment.StackTrace}");*/
        }
        }
    }
}
