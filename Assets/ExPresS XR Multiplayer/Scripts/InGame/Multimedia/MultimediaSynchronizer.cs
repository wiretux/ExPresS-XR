using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.Multimedia
{
    public abstract class MultimediaSynchronizer : NetworkBehaviour
    {
        /// <summary>
        /// The last media time. Used to detect jumps
        /// </summary>
        protected float lastMediaTime = 0;

        /// <summary>
        /// The last speed. Used to detect speed changes
        /// </summary>
        protected float lastSpeed = 1;

        bool playing;

        NetworkVariable<MultimediaSynchronizerData> multimediaData = new NetworkVariable<MultimediaSynchronizerData>();

        /// <summary>
        /// Returns the current player time
        /// </summary>
        /// <returns>The current player time</returns>
        protected abstract float GetCurrentPlayerTime();

        /// <summary>
        /// Returns if the player is currently running
        /// </summary>
        /// <returns>The running state of the player</returns>
        protected abstract bool GetIsPlaying();

        /// <summary>
        /// Returns the name of current clip in the player
        /// </summary>
        /// <returns>Clip name</returns>
        protected abstract string GetClipName();

        /// <summary>
        /// Resturns if the media conntent loops
        /// </summary>
        /// <returns>The loop state of the player</returns>
        protected abstract bool GetLoopMode();

        /// <summary>
        /// Resturns the speed of the media conntent
        /// </summary>
        /// <returns>The speed of the media conntent</returns>
        protected abstract float GetPlayerSpeed();

        /// <summary>
        /// Sets the speed of the media conntent
        /// </summary>
        protected abstract void SetPlayerSpeed(float speed);

        /// <summary>
        /// Sets the time of the multimedia player on the Client
        /// </summary>
        /// <param name="time">Server time of the player</param>
        protected abstract void SetPlayerTime(float time);

        /// <summary>
        /// Sets the running state of the multimedia player on the Client
        /// </summary>
        /// <param name="running">Server running state of the player</param>
        protected abstract void SetPlayerState(bool running);

        protected float lastSyncTime = 0;

        void Awake()
        {
            if(IsServer){
                lastMediaTime = GetCurrentPlayerTime();
                playing = GetIsPlaying();
            }
        }

        void Update()
        {
            //Check on the Server if the play state changed
            if (IsServer)
            {
                // Detect pause and stops
                if (playing != GetIsPlaying())
                {
                    playing = GetIsPlaying();
                    SyncMedia();
                }
                else if (GetPlayerSpeed() > lastSpeed)
                {
                    // Detect Speed changes
                    SyncMedia();
                }
                else if (GetIsPlaying())
                {
                    // Detect loops
                    bool looped = GetLoopMode() &&
                    GetCurrentPlayerTime() < lastMediaTime &&
                    lastMediaTime < 0.1;
                    if (!looped)
                    {
                        // Detect skips
                        float tolerance = 0.05f + Time.deltaTime * GetPlayerSpeed() * 3;
                        if (Mathf.Abs(GetCurrentPlayerTime() - lastMediaTime) > tolerance)
                        {
                            SyncMedia();
                        }
                    }
                }
                lastMediaTime = GetCurrentPlayerTime();
                lastSpeed = GetPlayerSpeed();
            }else if(GetIsPlaying() && Time.time > lastSyncTime + 1f)
            {
                //Compensate player desync
                lastSyncTime = Time.time;
                double currentTime = NetworkManager.ServerTime.Time;
                float timePassed = (float)(currentTime - multimediaData.Value.sendTime);
                float expectedTime = multimediaData.Value.streamTime + (timePassed * GetPlayerSpeed());
                if(Mathf.Abs(expectedTime - GetCurrentPlayerTime()) > 0.2f * GetPlayerSpeed())
                {
                    SetPlayerTime(expectedTime);
                }
            }
        }

        /// <summary>
        /// On the Client it sends a sync request to the server
        /// On a server it sends a sync rpc to all clients
        /// </summary>
        public void SyncMedia()
        {
            if (IsServer)
            {
                multimediaData.Value = CreateCurrentStreamData();
            }
            else
            {
                SyncMultimediaClient(multimediaData.Value, multimediaData.Value);
            }
        }


        /// <summary>
        /// At the start the Client sets the current multimedia data
        /// And subscribe to changes
        /// </summary>
        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (IsServer)
            {
                return;
            }
            else
            {
                SyncMultimediaClient(multimediaData.Value, multimediaData.Value);
                multimediaData.OnValueChanged += SyncMultimediaClient;
            }
        }

        /// <summary>
        /// Creates a multimedia synchronization data of the current state
        /// </summary>
        /// <returns>Multimedia synchronization data of the current state</returns>
        private MultimediaSynchronizerData CreateCurrentStreamData()
        {
            double sendTime = NetworkManager.ServerTime.Time; ;
            return new MultimediaSynchronizerData(GetCurrentPlayerTime(), GetPlayerSpeed(), sendTime, GetIsPlaying(), GetClipName());
        }

        protected void OnPrepared()
        {
            MultimediaSynchronizerData streamData = multimediaData.Value;
            double receivedTime = NetworkManager.ServerTime.Time;
            float delay = (float)(receivedTime - streamData.sendTime);
            SetPlayerSpeed(streamData.speed);
            SetPlayerTime(streamData.streamTime + (delay * streamData.speed));

            if (GetIsPlaying() != streamData.isPlaying)
            {
                SetPlayerState(streamData.isPlaying);
            }
        }

        /// <summary>
        /// Synchronizes the multimediaData on the client
        /// </summary>
        /// <param name="oldStreamData">The previous multimedia data on the server</param>
        /// <param name="newStreamData">The new multimedia data on the server</param>
        private void SyncMultimediaClient(MultimediaSynchronizerData oldStreamData, MultimediaSynchronizerData newStreamData)
        {
            // The Server allways has the current data so no sync is needed
            if (IsServer)
            {
                return;
            }

            if (GetClipName() != null && GetClipName() != newStreamData.clipName)
            {
                return;
            }
            
            if (GetIsPlaying() != newStreamData.isPlaying)
            {
                SetPlayerState(newStreamData.isPlaying);
            }

            if (newStreamData.speed != GetPlayerSpeed())
            {
                SetPlayerSpeed(newStreamData.speed);
            }
            
            double receivedTime = NetworkManager.ServerTime.Time;
            float delay = (float)(receivedTime - newStreamData.sendTime);
            float newTime = newStreamData.streamTime + (delay * newStreamData.speed);

            //Prevent micro syncs of the time       
            if(Mathf.Abs(newTime - GetCurrentPlayerTime()) > 0.2f * newStreamData.speed)
            {
                SetPlayerTime(newTime);
            }

            //Debug.Log("Synced media");
        }
    }
}