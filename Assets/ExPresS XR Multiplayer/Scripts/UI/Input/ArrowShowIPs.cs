using TMPro;
using UnityEngine;
using System;
using ExPresSXR.Multiplayer.Manager;
using System.Net.NetworkInformation;

namespace ExPresSXR.Multiplayer.Input
{
    public class ArrowShowIPs : MonoBehaviour
    {
        public TextMeshProUGUI text;

        private void Start()
        {
            // Also update when the network state changed
            NetworkChange.NetworkAddressChanged += (sender, args) => { UpdateField(); };
        }

        private void OnEnable()
        {
            UpdateField();
        }

        /// <summary>
        /// Updates the text field to show all ip adresses as normal ips and as arrows
        /// </summary>
        private void UpdateField()
        {
            text.text = "";
            string[] addresses = Array.ConvertAll(ConnectionUtils.GetIPAdresses(), ip => ip.ToString());
            if (addresses.Length == 0)
            {
                text.text = "No IP Found :(";
            }
            for (int i = 0; i < addresses.Length; ++i)
            {
                text.text += $"<font=\"LiberationSans SDF\"> Adress {i + 1}: {addresses[i]}</font> \n";
                text.text += ConnectionUtils.AddressToBaseFour(addresses[i]);

                if (i != addresses.Length - 1)
                {
                    text.text += "\n\n";
                }
            }
        }
    }
}