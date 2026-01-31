using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace ExPresSXR.Multiplayer.Manager
{
    public static class ConnectionUtils
    {
        /// <summary>
        /// Encodes a ip adress into a four digits base four number
        /// </summary>
        /// <param name="address">Ip adress that should be encoded</param>
        /// <returns>A the ip adress as four digits base four</returns>
        public static string AddressToBaseFour(string address)
        {
            // Split the ip adress into the 4 fields
            string[] fields = address.Split(".");
            string result = "";

            // Handle each field seperatly
            foreach (string field in fields)
            {
                // Parse the number
                int number = int.Parse(field);

                // If the number is zero we don't need to convert it
                if (number == 0)
                {
                    result += "0000.";
                    continue;
                }

                // Convert the number                
                string convertedNumber = "";
                while (number > 0)
                {
                    int remainder = number % 4;
                    convertedNumber = remainder + convertedNumber;
                    number /= 4;
                }

                // If it is not long enough pad the number so it is exactly 4 digits
                result += convertedNumber.PadLeft(4, '0') + ".";
            }

            return result.Substring(0, result.Length - 1);
        }

        /// <summary>
        /// Sets the ip in the unity transport if it exists
        /// </summary>
        /// <param name="ip">The ip it should set in the unity transport</param>
        public static void SetTransportIP(string ip)
        {
            //We only want to set correct ip adresses
            if (!IPAddress.TryParse(ip, out _))
            {
                Debug.LogError("Error: Invalid ip");
                return;
            }

            if (NetworkManager.Singleton != null)
            {
                UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                if (transport != null)
                {
                    transport.ConnectionData.Address = ip;
                }
                else
                {
                    Debug.LogError("Error: Unity transport not found");
                }
            }
            else
            {
                Debug.LogError("Error: Networkmanager not found");
            }
        }

        /// <summary>
        /// Gets the ip adress of the unity transport
        /// </summary>
        /// <returns>Returns the ip of the unity transport or an empty sting on an error</returns>              
        public static string GetTransportIP()
        {
            if (NetworkManager.Singleton != null)
            {
                UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                if (transport != null)
                {
                    string ip = transport.ConnectionData.Address;
                    //Check if the set value is a valid ip
                    if (!IPAddress.TryParse(ip, out _))
                    {
                        Debug.LogError("Error: Invalid ip");
                        return "";
                    }
                    return ip;
                }
                else
                {
                    Debug.LogError("Error: Unity transport not found");
                    return "";
                }
            }
            else
            {
                Debug.LogError("Error: Networkmanager not found");
                return "";
            }
        }

        /// <summary>
        /// Sets the port of the Transport Layer
        /// </summary>
        /// <param name="port">The port to set</param>
        public static void SetTransportPort(ushort port)
        {
            if (NetworkManager.Singleton != null)
            {
                UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
                if (transport != null)
                {
                    transport.ConnectionData.Port = port;
                }
                else
                {
                    Debug.LogError("Error: Unity transport not found");
                }
            }
            else
            {
                Debug.LogError("Error: Networkmanager not found");
            }
        }        

        /// <summary>
        /// Gets all the ip adresses of the device
        /// </summary>
        /// <returns>An array of all ip adresses of the device</returns>
        public static IPAddress[] GetIPAdresses()
        {
            List<IPAddress> Adresses = new List<IPAddress>();
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up)
                {
                    foreach (UnicastIPAddressInformation unicast in nic.GetIPProperties().UnicastAddresses)
                    {
                        if (unicast.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(unicast.Address))
                        {
                            Adresses.Add(unicast.Address);
                        }
                    }
                }
            }
            return Adresses.ToArray();
        }

        /// <summary>
        /// Gets all the broadcast adresses of the device
        /// </summary>
        /// <returns>An array of all broadcast adresses </returns>
        public static IPAddress[] GetBroadcastAdresses()
        {
            List<IPAddress> multicastAdresses = new List<IPAddress>();
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up)
                {
                    foreach (UnicastIPAddressInformation unicast in nic.GetIPProperties().UnicastAddresses)
                    {
                        if (unicast.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(unicast.Address))
                        {
                            //Debug.Log($"The Ip is {unicast.Address} and the Mask is {unicast.IPv4Mask}");
                            byte[] ipByte = unicast.Address.GetAddressBytes();
                            byte[] maskByte = unicast.IPv4Mask.GetAddressBytes();
                            byte[] broadcastByte = new byte[ipByte.Length];

                            for (int i = 0; i < ipByte.Length; i++)
                            {
                                broadcastByte[i] = (byte)(ipByte[i] | ~maskByte[i]);
                            }
                            multicastAdresses.Add(new IPAddress(broadcastByte));
                        }
                    }
                }
            }
            return multicastAdresses.ToArray();
        }

        /// <summary>
        /// The location of the ip config
        /// </summary>
        private static string configLocation = Application.persistentDataPath + "/ip.conf";

        /// <summary>
        /// Gets the configured IP adress
        /// </summary>
        /// <returns>The configured IP adress</returns>      
        public static IPAddress GetConfiguredIP()
        {
            if (File.Exists(configLocation) &&
            IPAddress.TryParse(File.ReadAllText(configLocation), out IPAddress address))
            {
                return address;
            }
            IPAddress.TryParse(GetTransportIP(), out IPAddress transportAddress);
            return transportAddress;
        }
        
        /// <summary>
        /// Writtes the ip in the config file.
        /// </summary>
        /// <param name="ip">The ip that should be written to the config</param>
        public static void SetConfiguredIP(string ip)
        {
            string configLocation = Application.persistentDataPath + "/ip.conf";
            SetTransportIP(ip);
            File.WriteAllText(Application.persistentDataPath + "/ip.conf", ip);
        }
    }
}