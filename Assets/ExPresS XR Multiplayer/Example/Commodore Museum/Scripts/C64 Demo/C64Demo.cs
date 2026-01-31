using ExPresSXR.Interaction;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;

namespace ExPresSXR.Multiplayer.Demo
{
    public class C64Demo : MonoBehaviour
    {
        public TagCheckSocketInteractor socket;

        public BaseButton button;

        public GameObject screen;
        public Material mat;

        [HideInInspector]
        public VideoPlayer player;

        [HideInInspector]
        public bool inIntro;

        protected FloppyInfo _floppy_info;
        public FloppyInfo floppy_info
        {
            get => _floppy_info;
            set {
                Color32 color;
                if (value == null)
                {
                    color = offColor;
                }
                else
                {
                    color = onColor;
                }

                if (render != null)
                {
                    setMaterialColor(color);
                }
                _floppy_info = value;
            }
        }

        protected Renderer render;

        private Color32 offColor = new Color32(72, 86, 102, 255);
        private Color32 onColor = new Color32(0, 0, 0, 255);

        void Start()
        {
            player = GetComponent<VideoPlayer>();

            if (socket != null &&
            (NetworkManager.Singleton == null ||
            NetworkManager.Singleton.IsServer))
            {
                socket.selectEntered.AddListener(AddedFloppy);
                socket.selectExited.AddListener(RemovedFloppy);
            }

            //Setup the playermaterial
            render = screen.GetComponent<Renderer>();
            var materials = render.materials;
            materials[2] = mat;
            render.materials = materials;
            player.targetMaterialRenderer = render;
            player.targetMaterialProperty = "_MyTex";
            setMaterialColor(offColor);
        }

        void setMaterialColor(Color32 color)
        {
            //Create Texture
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixels32(new[] { color });
            texture.Apply();
            //Apply Material
            render.materials[2].SetTexture("_MyTex", texture);
        }

        void AddedFloppy(SelectEnterEventArgs args)
        {
            Transform floppy = args.interactableObject.transform;
            if (floppy.TryGetComponent(out FloppyInfo info))
            {
                floppy_info = info;
                player.loopPointReached += IntroOver;
                player.clip = floppy_info.intro;
                player.playbackSpeed = floppy_info.intro_speed;
                player.Play();
                inIntro = true;
                SendRpcToClient();
            }
        }

        void IntroOver(VideoPlayer vp)
        {
            vp.loopPointReached -= IntroOver;
            inIntro = false;
            SendRpcToClient();
            vp.clip = floppy_info.main;
            player.playbackSpeed = floppy_info.main_speed;
            vp.Play();
        }

        void RemovedFloppy(SelectExitEventArgs args)
        {
            //Reset logic
            player.loopPointReached -= IntroOver;
            player.Stop();
            setMaterialColor(offColor);
            floppy_info = null;
            player.clip = null;
            SendRpcToClient();
        }

        void SendRpcToClient()
        {
            if (NetworkManager.Singleton != null &&
                NetworkManager.Singleton.IsServer &&
                TryGetComponent<C64DemoSync>(out C64DemoSync synchronizer)
                )
            {
                if(floppy_info != null && floppy_info.TryGetComponent(out NetworkObject netFloppy))
                {
                    synchronizer.SendSync(netFloppy, inIntro);
                }
                else
                {
                    synchronizer.SendSync(new NetworkObjectReference(), false);
                }
            }
        }
    }
}