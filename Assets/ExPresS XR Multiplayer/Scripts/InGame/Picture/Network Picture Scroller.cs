using System.Collections;
using System.Collections.Generic;
using ExPresSXR.Presentation.Pictures;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.Picture
{
    public class NetworkPictureScroller : PictureScrollViewer
    {
        /*NetworkPictureScrollerSyncronizer syncronizer;

        public new void Start()
        {
            syncronizer = GetComponent<NetworkPictureScrollerSyncronizer>();

            //Not a good way to detect actual button presses
            OnAutoScrollActive.AddListener(syncronizer.SetAutoScrollState);
            OnAutoScrollInactive.AddListener(syncronizer.DeactivateAutoScroll);

            base.Start();
        }

        public override void ChangeScrollValue(float value, bool controlSlider = true)
        {
            //We don't need to change the value if it is the same
            if (_scrollValue == Mathf.Clamp01(value)) return;
            if (NetworkManager.Singleton == null) return;

            if (NetworkManager.Singleton.IsServer)
            {
                //Debug.Log($"Server chanches to {value}");
                base.ChangeScrollValue(value, controlSlider);
                syncronizer.SetScrollValue(value);
            }

            else if (NetworkManager.Singleton.IsClient)
            {
                //Debug.Log($"Client chanches to {value}");
                base.ChangeScrollValue(value, controlSlider);
                syncronizer.ChangeScrollValueServerRPC(value);
            }
        }

        //Turn off clientside autoscroll
        override protected void Update()
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
            {
                base.Update();
            }
        }

        public void ChangeScroolValueOnClient(float value, bool controlSlider = true)
        {
            if (NetworkManager.Singleton.IsClient)
            {
                base.ChangeScrollValue(value, controlSlider);
            }
        }

        public void ChangeClientAutoscrollValues(bool left, bool right)
        {
            //Prevents the event fireing twice
            _autoScrollLeft = left;
            AutoScrollRight = right;
        }*/
    }
}