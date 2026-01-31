using TMPro;
using UnityEngine;

namespace ExPresSXR.Multiplayer.UI.Menu
{
    public class ErrorScreen : MonoBehaviour
    {
        public GameObject label;

        public void setError(string error)
        {
            label.GetComponent<TMP_Text>().SetText(error);
        }
    }
}
