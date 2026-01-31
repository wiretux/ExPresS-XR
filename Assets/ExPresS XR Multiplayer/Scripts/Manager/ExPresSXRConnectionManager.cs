using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace ExPresSXR.Multiplayer.Manager
{
    [AddComponentMenu("ExPresS XR Multiplayer/ExPresS XR Connection Manager")]
    [RequireComponent(typeof(NetworkManager))]
    [RequireComponent(typeof(UnityTransport))]
    public class ExPresSXRConnectionManager : MonoBehaviour
    {
        /// <summary>
        /// The secret the client shares in the connection approval
        /// </summary>
        [SerializeField]
        public string secret = "j2^LkPc@%XVc^uVLsQFMohYSfiDQ24RkZSM~P%fFRjuxUUXc#cSQAE722`";

        [SerializeField]
        public string defaultIP = "0.0.0.0";
        [SerializeField]
        public ushort defaultPort = 7777;

        [SerializeField]
        public float connectionTimeout = 5f;

        [SerializeField]
        public bool enableVoiceChat = true;

        [SerializeField]
        public bool enableXRDeviceSimulator = false;

        [SerializeField]
        public bool searchOnServer = false;

        [SerializeField]
        public float localNetworkTimeout = 5f;

        //References
        [SerializeField]
        public GameObject playerPrefab;
        [SerializeField]
        public GameObject voiceChatPrefab;
        [SerializeField]
        public GameObject xRDeviceSimulator;
        [SerializeField]
        public int returnMenuIndex = 0;
        [SerializeField]
        public int gameSceneIndex = 1;
        [SerializeField]
        public int clientDiscoveryPort = 7780;
        public int serverDiscoveryPort = 7781;

        public UnityEvent<string> onError;

        private NetworkManager networkManager;

        private SynchronizationContext mainThread;

        private bool _manualManagedExit = false;

        private int _currentMenuIndex = -1;

        public static ExPresSXRConnectionManager Singelton { get; private set; }

        private void OnValidate()
        {
            GetComponent<UnityTransport>().ConnectionData.Address = defaultIP;
            GetComponent<UnityTransport>().ConnectionData.Port = defaultPort;
        }

        private void Awake()
        {
            if (Singelton != null && Singelton != this)
            {
                Debug.LogWarning("Duplicate ConnectionManager found: Clearing it up");
                Destroy(gameObject);
                return;
            }

            Singelton = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            //Sets references and load ip
            networkManager = GetComponent<NetworkManager>();
            mainThread = SynchronizationContext.Current;
            LoadIp();
            ConnectionUtils.SetTransportPort(defaultPort);

            //Setup stop Callbacks for cleanup
            networkManager.OnClientStopped += OnClientStopped;
            networkManager.OnServerStopped += OnServerStopped;


            // If EnableXRDeviceSimulator is turned on spawn it in every Scene for Debuging
#if !UNITY_SERVER && !UNITY_ANDROID
            if (enableXRDeviceSimulator)
            {
                Instantiate(xRDeviceSimulator);
                SceneManager.sceneLoaded += (Scene scene, LoadSceneMode mode) => Instantiate(xRDeviceSimulator);
            }
#endif
#if UNITY_SERVER
            StartServer()
#endif
            // Request Permissions at the start of the Programm
#if UNITY_ANDROID
        if (enableVoiceChat && !Permission.HasUserAuthorizedPermission(Permission.Microphone))
            RquestAndroidPersissions();
#endif
        }

        /// <summary>
        /// Starts the host on all interfaces and sets it up
        /// </summary>
        public void StartHost()
        {
            if (!StartupValid())
            {
                return;
            }

            _currentMenuIndex = SceneManager.GetActiveScene().buildIndex;

            //Setup Callbacks
            SetupServerCallbacks();

            //The host by default runs on all interfaces
            ConnectionUtils.SetTransportIP("0.0.0.0");
            bool started = networkManager.StartHost();
            if (!started)
            {
                Debug.LogError("Error starting Server");
                return;
            }
            SetupServer();
        }

        /// <summary>
        /// Starts the server on the setup ip and sets it up
        /// </summary>
        public void StartServer()
        {
            if (!StartupValid())
            {
                return;
            }

            _currentMenuIndex = SceneManager.GetActiveScene().buildIndex;

            //Setup Callbacks
            SetupServerCallbacks();

            bool started = networkManager.StartServer();
            if (!started)
            {
                Debug.LogError("Error starting Server");
                return;
            }
            PrintIP();
            SetupServer();
        }

        /// <summary>
        /// Start a Connection Attept of the Client to the Server
        /// </summary>
        public void ConnectToIP()
        {
            if (!StartupValid())
            {
                return;
            }

            _currentMenuIndex = SceneManager.GetActiveScene().buildIndex;

            //Setup Error Callback
            networkManager.OnClientDisconnectCallback += ErrorOnDisconnectedClient;

            networkManager.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(secret);
            StartCoroutine(TryingConnection());
        }

        /// <summary>
        /// Start a the StartLocalHostDiscovery and auto connect on Host found
        /// </summary>
        public void StartLocalHostDiscovery()
        {
            if (!StartupValid())
            {
                return;
            }

            Debug.Log("Started Discovery");

            CancellationTokenSource broadcastTokenSource = new CancellationTokenSource();
            Thread listeningThread = new Thread(() => ListenForResponse(broadcastTokenSource));
            listeningThread.Start();
            Thread broadcastThread = new Thread(() => SendBroadcast(broadcastTokenSource));
            broadcastThread.Start();
        }

        /// <summary>
        /// Stops the Multiplayer
        /// </summary>
        /// <param name="manuallyManagedExit">If true the player gets not send back to the return menu. This can then be done manually</param>
        public void Stop(bool manualManagedExit = false)
        {
            if (!networkManager.IsListening)
            {
                Debug.LogError("The network is not running");
                return;
            }

            _manualManagedExit = manualManagedExit;

            networkManager.Shutdown();
        }

        /// <summary>
        /// Loads the Ip to the Unity Transport from the config if it exists
        /// If it does not exist it load the ip in defaultIP
        /// For the Client this is the IP it should connect to
        /// For the Server this is the IP it should listen to
        /// </summary>     
        private void LoadIp()
        {
            ConnectionUtils.SetTransportIP(defaultIP);

            String configuredIP = ConnectionUtils.GetConfiguredIP().ToString();
            if (configuredIP == null)
            {
                Debug.LogWarning("No valid configured IP found. Using 0.0.0.0");
                ConnectionUtils.SetTransportIP("0.0.0.0");
            }
            else if (configuredIP != ConnectionUtils.GetTransportIP())
            {
                // We have a custome IP configured  
                ConnectionUtils.SetTransportIP(configuredIP);
            }
        }

        /// <summary>
        /// Validates if a Multiplayer game can start
        /// </summary>
        /// <returns>If the multiplayer can be started</returns>
        private bool StartupValid()
        {
            if (networkManager.IsListening)
            {
                Debug.LogWarning("The network is already setup. Abbort startup");
                return false;
            }
            if (!GetBuildIndexExists(gameSceneIndex))
            {
                Debug.LogError("The game scene does not exist");
                onError.Invoke(ConnectionErrors.NO_GAME_SCENE);
                return false;
            }
            return true;
        }

        // Server
        // All code here is Server specific

        /// <summary>
        /// Setups the serverspecific callbacks on the Host and Server
        /// </summary>
        private void SetupServerCallbacks()
        {
            networkManager.OnClientDisconnectCallback += OnPlayerDisconnectedServer;
            networkManager.ConnectionApprovalCallback += ApproveConnection;
        }

        /// <summary>
        /// Setup the Server and Host
        /// </summary>
        private void SetupServer()
        {
            //We only do a Setup if the Server is running
            if (networkManager == null && networkManager.IsServer)
            {
                return;
            }

            //Make discoverable
            if (searchOnServer || networkManager.IsHost)
            {
                Thread thread = new Thread(HandleDiscoverRequest);
                thread.Start();
                Debug.Log("Searching for Clients started");
            }

            //Load into the game here here
            networkManager.SceneManager.OnLoadComplete += OnSceneLoadComplete;
            string sceneName = GetSceneByBuildIndex(gameSceneIndex);
            networkManager.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }

        /// <summary>
        /// Setup the Host/Server after the game has loaded
        /// </summary>
        /// <param name="clientId">The id of the client that loaded the scene</param>
        private void OnSceneLoadComplete(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
        {
            //Initalize the Server when loaded
            if (clientId == 0)
            {
                //Spawn a player when they connect
                networkManager.OnClientConnectedCallback += SpawnPlayer;

                //Setup the voice chat if enabled
                if (enableVoiceChat)
                {
                    SpawnVoiceChat();
                }

                //Handle players that connected to early
                foreach (var client in networkManager.ConnectedClients)
                {
                    Debug.LogWarning($"Client {client.Key} was already connected");
                    SpawnPlayer(client.Key);
                }

                //We don't need this again
                networkManager.SceneManager.OnLoadComplete -= OnSceneLoadComplete;
            }
        }

        /// <summary>
        /// Spawns a new Player on the Server
        /// </summary>
        private void SpawnVoiceChat()
        {
            if (voiceChatPrefab != null && networkManager != null && networkManager.IsServer)
            {
                GameObject voiceChatInstance = Instantiate(voiceChatPrefab);
                NetworkObject networkObject = voiceChatInstance.GetComponent<NetworkObject>();
                if (networkObject != null)
                {
                    networkObject.Spawn();
                }
            }
        }

        /// <summary>
        /// Spawns a new Player on the Server
        /// </summary>
        /// <param name="clientId">Client id of the new connected Player</param>
        private void SpawnPlayer(ulong clientId)
        {
            if (networkManager != null && networkManager.IsServer)
            {
                GameObject playerInstance = Instantiate(playerPrefab);
                NetworkObject networkObject = playerInstance.GetComponent<NetworkObject>();
                if (networkObject != null)
                {
                    networkObject.SpawnAsPlayerObject(clientId);
                }
            }
        }

        /// <summary>
        /// Handels the disconnection events of other players on the server
        /// </summary>
        /// <param name="clientId">The clients id who disconnected</param>
        private void OnPlayerDisconnectedServer(ulong clientId)
        {
            if (networkManager.IsServer)
            {
                // Despawn the Players correctly on the Server
                if (!networkManager.ConnectedClients.ContainsKey(clientId)) return;
                NetworkObject playerObject = networkManager.ConnectedClients[clientId].PlayerObject;
                if (playerObject != null)
                {
                    playerObject.Despawn(true);
                }
            }
        }

        private void OnServerStopped(bool host)
        {
#if UNITY_SERVER
            //On a dedicated Server we shutdown the Server
            Application.Quit();
#endif
            //For the host we clean up the callbacks
            networkManager.OnClientDisconnectCallback -= OnPlayerDisconnectedServer;
            networkManager.ConnectionApprovalCallback -= ApproveConnection;
        }

        /// <summary>
        /// On the Server only approve connections if they contain the correct password
        /// </summary>
        /// <param name="request">The Connection request the server gets</param>
        /// <param name="response">The Connection response the server sends</param>
        private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            Debug.Log("Atempted Connection!!!");
            string receivedSecret = Encoding.UTF8.GetString(request.Payload);

            bool isHost = request.ClientNetworkId == networkManager.LocalClientId;
            if (isHost || receivedSecret == secret)
            {
                response.Approved = true;
                Debug.Log("Player approved!");
            }
            else
            {
                response.Reason = "Invalid Secret";
                response.Approved = false;
                Debug.LogWarning("Invalid password, connection denied.");
            }
        }

        /// <summary>
        /// Waits for Client Discovery Requests and answers them
        /// </summary>
        private void HandleDiscoverRequest()
        {
            UdpClient udpServer = new UdpClient(serverDiscoveryPort);
            IPEndPoint sourcePoint = new IPEndPoint(IPAddress.Any, 0);
            Console.WriteLine("Started Server Lan Discovery");
            while (true)
            {
                try
                {
                    byte[] data = udpServer.Receive(ref sourcePoint);
                    Console.WriteLine($"Server recieved: {Encoding.ASCII.GetString(data)}");

                    if (Encoding.ASCII.GetString(data).Contains("DISCOVER_EXPRESSXR_SERVER"))
                    {
                        byte[] response = Encoding.ASCII.GetBytes("EXPRESSXR_SERVER_FOUND");
                        Console.WriteLine($"Sending EXPRESSXR_SERVER_FOUND to: {sourcePoint.Address}");
                        IPEndPoint clientPoint = new IPEndPoint(sourcePoint.Address, clientDiscoveryPort);
                        udpServer.Send(response, response.Length, clientPoint);
                    }
                }
                catch (SocketException)
                {
                    Debug.LogError("Error while listening for connections");
                    udpServer.Close();
                }
            }
        }

        /// <summary>
        /// Prints the ip adress of the netcode server and its arrow encoding to the console
        /// </summary>
        private void PrintIP()
        {
            string[] addresses;
            string transportIP = ConnectionUtils.GetTransportIP();
            //Check if there was an error or an invalid ip
            if (transportIP == "")
            {
                return;
            }

            // Check if the server listens on all interfaces or only one
            if (transportIP == "0.0.0.0")
            {
                addresses = Array.ConvertAll(ConnectionUtils.GetIPAdresses(), ip => ip.ToString());
            }
            else
            {
                addresses = new[] { transportIP };
            }

            //Print each address
            foreach (string address in addresses)
            {
                string convertedAddress = ConnectionUtils.AddressToBaseFour(address).Replace("0", " up ")
                                                            .Replace("1", " down ")
                                                            .Replace("2", " right ")
                                                            .Replace("3", " left ");
                print($"Started on IP {address} In Arrows: {convertedAddress}");
            }
        }

        /// <summary>
        /// Helper Function to get the Scenes by their Build Index
        /// </summary>
        /// <param name="index">Build Index of the Scene</param>
        /// <returns>The name of the scene at the index</returns>
        private string GetSceneByBuildIndex(int index)
        {
            //Use a workaround to make the scene load also in the editor
            string scenePath = SceneUtility.GetScenePathByBuildIndex(index); ;

            return scenePath.Substring(0, scenePath.Length - 6).Substring(scenePath.LastIndexOf('/') + 1);
        }

        /// <summary>
        /// Returns if a buildindex exits
        /// </summary>
        /// <param name="index">The buildindex to check</param>
        /// <returns></returns>
        private bool GetBuildIndexExists(int index)
        {
            return index >= 0 && index < SceneManager.sceneCountInBuildSettings;
        }

        // Client
        // All code here is Client specific

        /// <summary>
        /// Try to connect the Client to the Server
        /// If the connection is not possible before the timeout throws an error on the client
        /// </summary>
        private IEnumerator TryingConnection()
        {
            yield return null;
            yield return null;
            if (networkManager != null)
            {
                float startTime = Time.time;
                bool started = networkManager.StartClient();
                if (!started)
                {
                    onError.Invoke(ConnectionErrors.CLIENT_STARTING_ERROR);
                    yield break;
                }
                while (Time.time - startTime < connectionTimeout)
                {
                    if (networkManager.IsConnectedClient)
                    {
                        yield break;
                    }
                    yield return null;
                }
                networkManager.Shutdown();
                onError.Invoke(ConnectionErrors.CONNECTION_TIMEOUT);
            }
        }

        /// <summary>
        /// Send a discovery broadcast every second until it is canceled
        /// </summary>
        /// <param name="broadcastTokenSource">CancellationTokenSource that stops the discovery broadcast</param>
        private void SendBroadcast(CancellationTokenSource broadcastTokenSource)
        {
            //Give the Client Time to start listening
            Thread.Sleep(300);
            UdpClient udpClientSender = new UdpClient();
            udpClientSender.EnableBroadcast = true;
            byte[] request = Encoding.ASCII.GetBytes("DISCOVER_EXPRESSXR_SERVER");
            IPAddress[] broadCastAdresses = ConnectionUtils.GetBroadcastAdresses();
            while (!broadcastTokenSource.Token.IsCancellationRequested)
            {
                foreach (IPAddress address in broadCastAdresses)
                {
                    IPEndPoint broadCastPoint = new IPEndPoint(address, serverDiscoveryPort);
                    udpClientSender.Send(request, request.Length, broadCastPoint);
                }
                Thread.Sleep(1000);
            }
            udpClientSender.Close();
            broadcastTokenSource.Dispose();
            mainThread.Post(_ =>
                    {
                        Debug.Log("Ended Broadcast/Search Thread");
                    }, null);
        }

        /// <summary>
        /// Listen on the Client if a Host is answering
        /// </summary>
        /// <param name="broadcastTokenSource">CancellationTokenSource that allows to stop the discovery broadcast</param>
        private void ListenForResponse(CancellationTokenSource broadcastTokenSource)
        {
            UdpClient udpClient = new UdpClient(clientDiscoveryPort);
            try
            {
                IPEndPoint hostAddress = new IPEndPoint(IPAddress.Any, 0);
                //We want to timeout after localNetworkTimeout seconds
                udpClient.Client.ReceiveTimeout = Mathf.FloorToInt(localNetworkTimeout * 1000);

                //We try to wait here for a response
                byte[] responseData = udpClient.Receive(ref hostAddress);
                string responseMessage = Encoding.ASCII.GetString(responseData);
                udpClient.Close();
                broadcastTokenSource.Cancel();

                //Check if we found a ExpressXR Server
                if (responseMessage.Contains("EXPRESSXR_SERVER_FOUND"))
                {
                    Debug.Log($"Host found at IP: {hostAddress.Address}");
                    string ip = hostAddress.Address.ToString();
                    mainThread.Post(_ =>
                    {
                        broadcastTokenSource.Cancel();
                        ConnectionUtils.SetTransportIP(ip);
                        // Because we have now the ip now we can try to connect
                        // Alternatively in the future fire a event here to ask the client
                        ConnectToIP();
                    }, null);
                }
                else
                {
                    Debug.LogError($"Unexpected Answer");
                    mainThread.Post(_ =>
                    {
                        onError.Invoke(ConnectionErrors.DISCOVERY_WRONG_DATA);
                    }, null);
                }
            }
            catch (SocketException)
            {
                udpClient.Close();
                broadcastTokenSource.Cancel();
                mainThread.Post(_ =>
                    {
                        onError.Invoke(ConnectionErrors.DISCOVERY_TIMEOUT);
                    }, null);
            }
        }

        private void OnClientStopped(bool host)
        {
            if (host)
            {
                Debug.Log("The Host was stoped");
            }
            else
            {
                Debug.Log("The Client was stoped");
            }

            networkManager.OnClientDisconnectCallback -= ErrorOnDisconnectedClient;

            if (GetBuildIndexExists(returnMenuIndex))
            {
                int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
                if (!_manualManagedExit && currentSceneIndex != _currentMenuIndex)
                {
                    string menu = GetSceneByBuildIndex(returnMenuIndex);
                    SceneManager.LoadSceneAsync(menu, LoadSceneMode.Single);
                }
            }
            else
            {
                Debug.LogWarning("Return Menu does not exist. Can not send the player back");
            }

            // Reset the IP
            LoadIp();
        }

        /// <summary>
        /// Handels the disconnection of own client
        /// </summary>
        /// <param name="clientId">The clients id who disconnected</param>
        private void ErrorOnDisconnectedClient(ulong clientId)
        {
            if (clientId != networkManager.LocalClientId) return;

            // We don't want to show a error if we are in a shutdown
            if (networkManager.ShutdownInProgress) return;

            //Show a error based on the disconnection reason
            string disconnectReason = networkManager.DisconnectReason;

            //If we are in the main menu we don't need to delay the error
            string mainMenu = GetSceneByBuildIndex(returnMenuIndex);
            if (SceneManager.GetActiveScene().name == mainMenu)
            {
                HandleDisconnectErrors(disconnectReason);
                return;
            }

            void onLoaded(Scene scene, LoadSceneMode mode)
            {
                HandleDisconnectErrors(disconnectReason);
                SceneManager.sceneLoaded -= onLoaded;
            }

            //We need to wait until the main menu has loaded again     
            SceneManager.sceneLoaded += onLoaded;

        }

        /// <summary>
        /// If provided a reason handles disconnects on the client
        /// </summary>
        /// <param name="reason">The reason for the disconnect</param>
        private void HandleDisconnectErrors(string reason)
        {
            Debug.LogWarning($"Lost connection to the server because {reason}");
            if (reason == ConnectionErrors.CONNECTION_INVALID_SECRET)
            {
                onError.Invoke(ConnectionErrors.CONNECTION_INVALID_SECRET);
            }
            else
            {
                onError.Invoke(ConnectionErrors.CONNECTION_LOST);
            }
        }

        /// <summary>
        /// Request permission for the microphone on android headsets like the quest
        /// </summary>
        private void RquestAndroidPersissions()
        {
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += permission =>
            {
                //TODO: Add a notification that the permission is granted
            };
            callbacks.PermissionDenied += permission =>
            {
                Permission.RequestUserPermission(Permission.Microphone, callbacks);
            };
            callbacks.PermissionDeniedAndDontAskAgain += permission =>
            {
                //TODO: Tell the user to enable it manually
                Debug.LogError("User denied permission. Audio will not work");
            };
            Permission.RequestUserPermission(Permission.Microphone, callbacks);
        }
    }
}