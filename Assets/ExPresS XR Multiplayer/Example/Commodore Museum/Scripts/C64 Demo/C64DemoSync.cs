using ExPresSXR.Multiplayer.InGame.Multimedia;
using Unity.Netcode;

namespace ExPresSXR.Multiplayer.Demo
{
    public class C64DemoSync : NetworkBehaviour
    {
        C64Demo demo;

        double lastUpdate = 0;

        void Awake()
        {
            demo = GetComponent<C64Demo>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (!IsServer)
            {
                GetDataSyncServerRpc();
            }
        }

        public void SendSync(NetworkObjectReference floppy, bool intro)
        {
            double sendTime = NetworkManager.ServerTime.Time;
            RpcParams targetParams = new RpcParams
            {
                Send = RpcTarget.NotMe
            };
            SyncVideoRpc(floppy, intro, sendTime, targetParams);
        }

        [Rpc(SendTo.Server)]
        private void GetDataSyncServerRpc(RpcParams rpcParams = default)
        {
            if (demo.floppy_info.TryGetComponent(out NetworkObject netobj))
            {
                double sendTime = NetworkManager.ServerTime.Time;
                RpcParams targetParams = new RpcParams
                {
                    Send = RpcTarget.Single(rpcParams.Receive.SenderClientId, RpcTargetUse.Temp)
                };

                SyncVideoRpc(netobj, demo.inIntro, sendTime, targetParams);
            }
        }

        [Rpc(SendTo.SpecifiedInParams)]
        private void SyncVideoRpc(NetworkObjectReference floppy, bool intro, double sendTime, RpcParams rpcParams = default)
        {
            // Prevent racing conditions on client joins
            if (lastUpdate > sendTime)
            {
                return;
            }
            lastUpdate = sendTime;

            if (floppy.TryGet(out NetworkObject netobj))
            {
                if (netobj.TryGetComponent(out FloppyInfo data))
                {
                    demo.floppy_info = data;
                    if (intro)
                    {
                        demo.player.clip = data.intro;
                        demo.player.playbackSpeed = data.intro_speed;
                    }
                    else
                    {
                        demo.player.clip = data.main;
                        demo.player.playbackSpeed = data.main_speed;
                    }

                    if (TryGetComponent(out VideoSynchronizer videoSync))
                    {
                        videoSync.SyncMedia();
                    }
                }
            }
            else
            {
                demo.floppy_info = null;
                demo.player.Stop();
                demo.player.clip = null;
            }
        }
    }
}