using UnityEngine;
using UnityEngine.Video;

namespace ExPresSXR.Multiplayer.InGame.Multimedia{
    [RequireComponent(typeof(VideoPlayer))]
    public class VideoSynchronizer : MultimediaSynchronizer
    {
        private VideoPlayer player;

        void Awake()
        {
            //Videoplayer specific check if Video is started
            player = GetComponent<VideoPlayer>();
        }

        protected override float GetCurrentPlayerTime()
        {
            if(player != null)
            {
                return (float)player.time;
            }
            else
            {
                return 0;
            }
        }

        protected override bool GetIsPlaying()
        {
            if(player != null)
            {
                return player.isPlaying;
            }
            else
            {
                return false;
            }
        }

        protected override void SetPlayerState(bool running)
        {
            if(player != null)
            {
                if (running)
                {
                    player.Play();
                }
                else
                {
                    player.Stop();
                }
            }
        }

        protected override void SetPlayerTime(float time)
        {
            if(player != null)
            {
                player.time = time;
            } 
        }

        protected override bool GetLoopMode()
        {
            if (player != null)
            {
                return player.isLooping;
            }
            else
            {
                return false;
            }
        }

        protected override float GetPlayerSpeed()
        {
            if (player != null)
            {
                return player.playbackSpeed;
            }
            else
            {
                return 1;
            }
        }

        protected override void SetPlayerSpeed(float speed)
        {
            if (player != null)
            {
                player.playbackSpeed = speed;
                
            }
        }

        protected override string GetClipName()
        {
            if (player != null && player.clip != null)
            {
                return player.clip.name;
            }
            else
            {
                return "";
            }
        }
    }
}
