using ExPresSXR.Multiplayer.Manager;
using ExPresSXR.UI.Menu;
using UnityEngine;

namespace ExPresSXR.Multiplayer.UI.Menu
{

    public class MultiplayerMenuManager : MenuManager
    {
#if !UNITY_SERVER
        /// <summary>
        /// Container for all errors that should be handled.
        /// </summary>
        [Tooltip("Container for all errors that should be handled.")]
        [SerializeField]
        private Transform _errorContainer;

        public BasicMenuLogic loadingScreen;

        private Transform mainMenu;

        private ExPresSXRConnectionManager connectionManager;


        private void Awake()
        {
            SetupNetwork();
        }

        protected override void Start()
        {
            mainMenu = _startMenu;
            //Override default startMenu when a error ocourse
            if (_errorContainer.gameObject.activeInHierarchy)
            {
                _startMenu = _errorContainer;
            }
            ActivateStartMenu();
            SetupNetwork();
        }

        // <summary>
        /// Setups the connectionManager and the error handeling
        /// </summary>
        private void SetupNetwork()
        {
            connectionManager = ExPresSXRConnectionManager.Singelton;
            if (connectionManager != null)
            {
                connectionManager.onError.RemoveListener(OnError);
                connectionManager.onError.AddListener(OnError);
            }
        }

        /// <summary>
        /// Goes to a different menu from the main menu
        /// </summary>
        /// <param name="menu">The menu it should switch to</param>
        private void GoToMenuFromMainMenu(BasicMenuLogic menu)
        {
            mainMenu.GetComponent<BasicMenuLogic>().GoToMenu(menu);
        }

        /// <summary>
        /// Exposes the StartLocalHostDiscovery to the ui
        /// </summary>
        public void StartLocalClient()
        {
            GoToMenuFromMainMenu(loadingScreen);
            connectionManager.StartLocalHostDiscovery();
        }

        /// <summary>
        /// Exposes the StartHost to the ui
        /// </summary>
        public void StartHost()
        {
            GoToMenuFromMainMenu(loadingScreen);
            connectionManager.StartHost();
        }

        /// <summary>
        /// Exposes ConnectToIP to the ui
        /// </summary>
        public void StartServerConnection()
        {
            GoToMenuFromMainMenu(loadingScreen);
            connectionManager.ConnectToIP();
        }

        /// <summary>
        /// Goes to the error component and sets the error as the text
        /// </summary>
        /// <param name="error">The error that occurred</param>
        private void OnError(string error)
        {
            _errorContainer.GetComponent<ErrorScreen>().setError(error);
            loadingScreen.GoToMenu(_errorContainer.GetComponent<BasicMenuLogic>());
        }
#endif
    }
}