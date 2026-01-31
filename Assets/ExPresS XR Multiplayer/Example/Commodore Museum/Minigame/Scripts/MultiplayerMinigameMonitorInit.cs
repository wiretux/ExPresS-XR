using UnityEngine;

namespace ExPresSXR.Multiplayer.Demo.MiniGame
{
    public class MultiplayerMinigameMonitorInit : MonoBehaviour
    {
        public Material UiMaterial;
        void Start()
        {
            UpdateUi();
        }

        void UpdateUi()
        {
            Renderer render = GetComponent<Renderer>();
            if (UiMaterial != null && render != null)
            {
                Material[] materials = render.materials;
                materials[2] = UiMaterial;
                render.materials = materials;
            }
        }
    }
}