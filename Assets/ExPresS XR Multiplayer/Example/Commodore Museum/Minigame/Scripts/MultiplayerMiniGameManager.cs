using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ExPresSXR.Interaction;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.Demo.MiniGame
{
    public class MultiplayerMiniGameManager : NetworkBehaviour
    {
        [SerializeField]
        private MultiplayerMiniGameUi ui;
        [SerializeField]
        private BaseButton button;
        public MultiplayerMinigameCreateTable table;

        public GameObject ball;

        //Times for the timer
        public int minTime = 5;
        public int maxTime = 10;

        public float lobbyTime = 5f;

        //State: 
        // 0 is not stated
        // 1 is lobby
        // 2 is game ongoing
        // 3 is show results
        private NetworkVariable<int> state = new NetworkVariable<int>(-1);
        private NetworkVariable<int> StartPlayerCount = new NetworkVariable<int>(-1);
        private NetworkVariable<int> StartTimer = new NetworkVariable<int>(-1);
        private List<int> PlayerIndex = new List<int>();

        //Server Specific
        List<ulong> PlayerIds = new List<ulong>();

        //Client Specific
        int playerIndex = -1;
        bool isParticipant = false;

        //Used to lock if a player has joined/left
        bool playerLeft = false;
        bool playerJoined = false;

        void StartGame()
        {
            //If there are not enough players it can't start 
            if (PlayerIds == null || PlayerIds.Count < 2)
            {
                return;
            }
            if (table == null)
            {
                return;
            }

            state.Value = 2;

            //Start the game
            StartCoroutine(Round());
        }

        void PlayerLeft(ulong id)
        {
            if ((state.Value == 1 || state.Value == 2) && PlayerIds.Contains(id))
            {
                PlayerIds.Remove(id);
                PlayerIndex.RemoveAt(PlayerIds.Count);
                playerLeft = true;
            }
        }

        IEnumerator Round()
        {
            GameObject currentObj = null;

            while (PlayerIndex.Count > 1)
            {
                //Spawn the Ball at a random players pannel
                Vector3[] spawnPoints = table.GetTablePartitionMiddles(StartPlayerCount.Value);
                ball.transform.position = spawnPoints[Random.Range(0, PlayerIndex.Count)];

                //Spawn Ball
                currentObj = Instantiate(ball);
                currentObj.GetComponent<NetworkObject>().Spawn();
                MultiplayerMinigameJoystickSync currentObjNetwork = currentObj.GetComponent<MultiplayerMinigameJoystickSync>();
                currentObjNetwork.pos.Value = table.transform.position;

                //round end by timer/Leave
                float timer = 0f;
                int timeout = GetRandomTimerTime();

                SendSyncTable();

                //What happens in a round
                while (true)
                {
                    //ball.SetActive(true);
                    timer += Time.deltaTime;

                    //Remove player that has left
                    if (playerLeft)
                    {
                        playerLeft = false;
                        break;
                    }

                    //Position where the ball is
                    int segmentid = table.GetCurrentSegmentIndex(PlayerIndex.Count, currentObj.transform.position);

                    //Update the Owner correctly
                    if (PlayerIds[segmentid] != currentObjNetwork.ownerId.Value)
                    {
                        currentObjNetwork.ownerId.Value = PlayerIds[segmentid];
                    }

                    //Remove player with ball inside
                    if (timer > timeout)
                    {


                        //Inform Client that it has lost
                        HasLostClientRPC(PlayerIds.Count <= 2, GetSpecificClientParams(PlayerIds[segmentid]));
                        yield return new WaitForSeconds(2f);

                        int playerid = PlayerIndex[segmentid];
                        PlayerIndex.RemoveAt(segmentid);
                        PlayerIds.RemoveAt(segmentid);
                        Debug.Log($"Removed Player from minigame {playerid}");
                        break;
                    }
                    yield return null;
                }

                if (PlayerIds.Count >= 2)
                {
                    currentObj.GetComponent<NetworkObject>().Despawn();
                    SendSyncTable();
                }

                //Only check every frame
                yield return null;
            }
            //If there is a ball object make it un grab able
            if (currentObj != null)
            {
                currentObj.GetComponent<MultiplayerMinigameJoystickSync>().EndGame();
            }
            Debug.Log($"The mini game is over! Player {PlayerIds[0]} with the color {GetPlayerColors(StartPlayerCount.Value)[PlayerIndex[0]]} has won!");
            SncGameEndClientRpc(PlayerIndex[0], StartPlayerCount.Value);
            state.Value = 3;
            yield return new WaitForSeconds(5f);
            //If there is a ball object despawn it
            if (currentObj != null)
            {
                currentObj.GetComponent<NetworkObject>().Despawn();
            }
            Cleanup();
            state.Value = 0;
        }

        IEnumerator StartLobby()
        {
            float timer = 0;
            StartTimer.Value = (int)Mathf.Floor(lobbyTime);
            while (timer < lobbyTime)
            {
                timer += Time.deltaTime;

                // Reset if a player has joined 
                // and update Network Variable
                if (playerJoined || playerLeft)
                {
                    StartPlayerCount.Value = PlayerIds.Count;
                    timer = 0;
                    playerJoined = false;
                    playerLeft = false;
                }

                //Reset if there are not enough players
                if (PlayerIds == null ||
                PlayerIds.Count < 2)
                {
                    timer = 0;
                    StartTimer.Value = -1;
                    yield return null;
                    continue;
                }

                //Update timer

                int uiTimer = (int)Mathf.Floor(lobbyTime - timer);
                if (uiTimer != StartTimer.Value && uiTimer > 0)
                {
                    StartTimer.Value = uiTimer;
                }

                yield return null;
            }
            StartGame();
        }

        void JoinPlayer(ulong id)
        {
            Debug.Log("Player joined minigame");
            if (state.Value == 0)
            {
                state.Value = 1;
                StartCoroutine(StartLobby());
            }
            else if (state.Value > 1)
            {
                return;
            }

            if (!PlayerIds.Contains(id))
            {
                int index = PlayerIds.Count;
                PlayerIndex.Add(index);
                PlayerIds.Add(id);

                JoinClientRPC(index, GetSpecificClientParams(id));

                playerJoined = true;
            }
        }

        //RPCS

        [ServerRpc(RequireOwnership = false)]
        public void JoinServerRPC(ServerRpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            JoinPlayer(sender);
        }

        [ClientRpc]
        void JoinClientRPC(int playerIndex, ClientRpcParams clientRpcParams = default)
        {
            isParticipant = true;

            this.playerIndex = playerIndex;
            ui.SetLobbyHasJoined(isParticipant);
        }

        //Send to the Client to inform it that it has lost
        [ClientRpc]
        void HasLostClientRPC(bool lastgame, ClientRpcParams clientRpcParams = default)
        {
            isParticipant = false;
            playerIndex = -1;
            ui.SetLobbyHasJoined(false);

            // Allow last player to see winer
            if (!lastgame)
            {
                ui.SetScreen("Participant lost");
            }
        }

        void SendSyncTable(ClientRpcParams ClientParameters = default)
        {
            //Masks the current player list as a uint
            //Problem max 32 players but most efficent
            uint playerMask = 0;
            for (int i = 0; i < StartPlayerCount.Value; i++)
            {
                if (PlayerIndex.Contains(i))
                {
                    playerMask |= 1u << i;
                }
            }
            SyncTableClientRPC(StartPlayerCount.Value, playerMask, ClientParameters);
        }

        [ClientRpc]
        void SyncTableClientRPC(int startPlayerCount, uint playerMask, ClientRpcParams ClientParameters = default)
        {
            ClientNetworkUpdateTable(startPlayerCount, playerMask);
        }

        [ClientRpc]
        void SncGameEndClientRpc(int winner, int StartPlayerCount, ClientRpcParams rpcParams = default)
        {
            Color color = GetPlayerColors(StartPlayerCount)[winner];
            ui.SetColorWinner(color);
            if (winner == playerIndex)
            {
                ui.SetScreen("Winner");
            }
            else
            {
                ui.SetScreen("Winner show");
            }
            ClientCleanup();
        }

        void UpdateClientState(int previous, int current)
        {
            switch (current)
            {
                case 0:
                    button.inputDisabled = false;
                    table.ClearTable();
                    ui.SetScreen("Start");
                    break;
                case 1:
                    if (isParticipant)
                    {
                        button.inputDisabled = true;
                    }
                    else
                    {
                        button.inputDisabled = false;
                    }
                    ui.SetScreen("Lobby");
                    break;
                case 2:
                    button.inputDisabled = true;
                    if (isParticipant)
                    {
                        setPlayerColor();
                        ui.SetScreen("Participant");
                    }
                    else
                    {
                        ui.SetScreen("Viewer");
                    }
                    break;
                case 3:
                    button.inputDisabled = true;
                    break;
            }
        }

        void UpdateClientLobbyText(int previous, int current)
        {
            ui.SetLobbyNumber(current);
        }

        void TimerChanged(int previous, int current)
        {
            ui.SetTimerText(current);
        }

        public void PressJoinButton()
        {
            if (!isParticipant)
                JoinServerRPC();
        }

        void setPlayerColor()
        {
            Color color = GetPlayerColors(StartPlayerCount.Value)[playerIndex];
            ui.SetColorPlayer(color);
        }

        // Start is called before the first frame update
        void Start()
        {
            if (NetworkManager.Singleton == null)
            {
                return;
            }

            if (IsClient)
            {
                state.OnValueChanged += UpdateClientState;
                StartPlayerCount.OnValueChanged += UpdateClientLobbyText;
                StartTimer.OnValueChanged += TimerChanged;
            }

            if (IsServer)
            {
                state.Value = 0;
                NetworkManager.Singleton.OnClientConnectedCallback += PlayerJoin;
                NetworkManager.Singleton.OnClientDisconnectCallback += PlayerLeft;
            }

            //Debug fake join
            /*if (IsServer)
            {
                JoinPlayer(69);
                JoinPlayer(70);
            }*/

            //table.RepartionTable(GetPlayerColors(3).ToArray());
        }

        //This is called when all network variables are synced
        public override void OnNetworkSpawn()
        {
            //Sync Joining Client
            if (IsClient && !IsHost)
            {
                UpdateClientState(-1, state.Value);
                UpdateClientLobbyText(-1, StartPlayerCount.Value);
            }

            if (IsClient && IsHost)
            {
                UpdateClientState(-1, state.Value);
            }
        }

        private void PlayerJoin(ulong player)
        {
            ClientRpcParams clientParameters = GetSpecificClientParams(player);
            if (state.Value == 3)
            {
                SncGameEndClientRpc(PlayerIndex[0], StartPlayerCount.Value, clientParameters);
            }
            else if (state.Value == 2 && StartPlayerCount.Value != -1)
            {
                SendSyncTable(clientParameters);
            }
        }

        //Helper functions
        void ClientCleanup()
        {
            isParticipant = false;
            playerIndex = -1;
            ui.SetLobbyHasJoined(false);
        }
        void Cleanup()
        {
            table.ClearTable();
            StartPlayerCount.Value = 0;
            StartTimer.Value = -1;
            PlayerIndex.Clear();
            PlayerIds.Clear();
            playerLeft = false;
            playerJoined = false;
        }

        void ClientNetworkUpdateTable(int startPlayerCount, uint mask)
        {
            ClientLocalUpdateTable(MaskToList(startPlayerCount, mask), startPlayerCount);
        }

        void ClientLocalUpdateTable(List<int> localIndex, int startPlayerCount)
        {
            Color[] colors = GetPlayerColors(startPlayerCount)
            .Where((item, idx) => localIndex.Contains(idx)).ToArray();
            table.RepartionTable(colors);
        }

        int GetRandomTimerTime()
        {
            return Random.Range(minTime, maxTime);
        }

        List<Color> GetPlayerColors(int n)
        {
            List<Color> colors = new List<Color>();
            for (int i = 0; i < n; i++)
            {
                colors.Add(Color.HSVToRGB((float)i / n, 0.8f, 0.9f));
            }

            return colors;
        }
        ClientRpcParams GetSpecificClientParams(ulong reciver)
        {
            return GetSpecificClientsParams(new ulong[] { reciver });
        }

        ClientRpcParams GetSpecificClientsParams(ulong[] recivers)
        {
            return new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = recivers
                }
            };
        }

        List<int> PlayerIndexToLocalList()
        {
            List<int> localIndex = new List<int>();

            foreach (int index in PlayerIndex)
            {
                localIndex.Add(index);
            }
            return localIndex;
        }

        List<int> MaskToList(int startPlayerCount, uint mask)
        {
            List<int> localIndex = new List<int>();

            for (int i = 0; i < startPlayerCount; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    localIndex.Add(i);
                }
            }

            return localIndex;
        }
    }
}