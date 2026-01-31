using UnityEngine;
using TMPro;

namespace ExPresSXR.Multiplayer.Demo
{
    [ExecuteInEditMode]
    public class FloppyText : MonoBehaviour
    {
        [TextArea]
        public string FloppyName;

        void Update()
        {
            // Only run in editor (not during play mode)
            if (!Application.isPlaying)
            {
                TMP_Text[] textComponents = GetComponentsInChildren<TMP_Text>(true);

                foreach (TMP_Text tmp in textComponents)
                {
                    tmp.text = FloppyName;
                }
            }
        }
    }
}