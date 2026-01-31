using System.Collections;
using System.Collections.Generic;
using ExPresSXR.Interaction.ValueRangeInteractable;
using ExPresSXR.Presentation.Pictures;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

namespace ExPresSXR.Multiplayer.InGame.Picture
{
    public class NetworkPictureScrollerSyncronizer : NetworkBehaviour
    {
        /*NetworkPictureScroller scroller;
        public NetworkVariable<float> scrollValue = new NetworkVariable<float>(0f);
        public NetworkVariable<autoScrollValue> AutoScrollValue =
        new NetworkVariable<autoScrollValue>();

        //Is needed to disable syncing autoscroll when Client connects
        private bool init;

        public void Start()
        {
            scroller = GetComponent<NetworkPictureScroller>();

            if (IsClient)
            {
                scroller.OnPictureDataChanged.AddListener(FirstSyncPictureState);
                scrollValue.OnValueChanged += OnScrollValueChanged;
                AutoScrollValue.OnValueChanged += OnAutoValueChanged;
            }
        }

        //Allows to set the auto Scroll State on a Client/Server
        public void SetAutoScrollState(bool left, bool right)
        {
            //Prevent unnecicary requests
            if (AutoScrollValue.Value != null && AutoScrollValue.Value == new autoScrollValue(left, right))
                return;
            Debug.Log($"On Server {IsServer} Auto {left} und {right} und {AutoScrollValue.Value == new autoScrollValue(left, right)}");
            if (IsServer)
            {
                AutoScrollValue.Value = new autoScrollValue(left, right);
            }
        }

        //Allows to deactivate auto Scroll State on a Client/Server
        public void DeactivateAutoScroll()
        {
            SetAutoScrollState(false, false);
        }

        void OnAutoValueChanged(autoScrollValue oldValue, autoScrollValue newValue)
        {
            if (IsClient && !IsHost && oldValue != newValue)
            {
                Debug.Log("apply");
                scroller.ChangeClientAutoscrollValues(newValue.left, newValue.right);
            }
        }

        //Sync a new Client to the correct picture on connection
        void FirstSyncPictureState()
        {
            scroller.ChangeScroolValueOnClient(scrollValue.Value, true);
            scroller.OnPictureDataChanged.RemoveListener(FirstSyncPictureState);
            init = true;
        }

        //Sync all clients to the same picture
        void OnScrollValueChanged(float oldValue, float newValue)
        {
            if (IsClient)
            {
                scroller.ChangeScroolValueOnClient(newValue, true);
            }
        }

        public void SetScrollValue(float value)
        {
            scrollValue.Value = value;
        }

        public void ButtonPressLeft(bool left)
        {
            Debug.Log("Pressed left");
            if (IsServer || IsHost) return;
            SetAutoScrolStateServerRPC(left, AutoScrollValue.Value.right);
        }
        public void ButtonPressRight(bool right)
        {
            Debug.Log("Pressed right");
            if (IsServer || IsHost) return;
            SetAutoScrolStateServerRPC(AutoScrollValue.Value.left, right);
        }

        //Request a change of the picture
        [ServerRpc(RequireOwnership = false)]
        public void ChangeScrollValueServerRPC(float value)
        {
            scroller.ChangeScrollValue(value, true);
        }

        //Request a change of the autoscrol
        [ServerRpc(RequireOwnership = false)]
        public void SetAutoScrolStateServerRPC(bool left, bool right)
        {
            Debug.Log("Server recieved");
            //Update it before applying the values;
            SetAutoScrollState(left, right);
            scroller.ChangeClientAutoscrollValues(left, right);
        }

    }






    public struct autoScrollValue : INetworkSerializable
    {
        public bool left;
        public bool right;

        public autoScrollValue(bool left, bool right)
        {
            this.left = left;
            this.right = right;
        }

        // override object.Equals
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            autoScrollValue otherValue = (autoScrollValue)obj;

            return otherValue.left == left && otherValue.right == right;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static bool operator ==(autoScrollValue a, autoScrollValue b) => Equals(a, b);

        public static bool operator !=(autoScrollValue a, autoScrollValue b) => !(a == b);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref left);
            serializer.SerializeValue(ref right);
        }*/
    }
}