using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.Multimedia{
    [RequireComponent(typeof(AudioSource))]
    public class AudioSynchronizer : MultimediaSynchronizer
    {
        private AudioSource player;

        void Awake()
        {
            player = GetComponent<AudioSource>();
        }

        protected override float GetCurrentPlayerTime()
        {
            if(player != null)
            {
                return player.time;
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

        protected override void SetPlayerTime(float time)
        {
            if(player != null)
            {
                player.time = time;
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

        protected override bool GetLoopMode()
        {
            if (player != null)
            {
                return player.loop;
            }
            else
            {
                return false;
            }
        }

        protected override float GetPlayerSpeed()
        {
            return 1;
        }

        protected override void SetPlayerSpeed(float speed)
        {
            // audio elements can't modify the speed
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
