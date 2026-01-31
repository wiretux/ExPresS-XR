using System.Collections;
using ExPresSXR.Multiplayer.Manager;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ExPresSXR.Multiplayer.Input
{
    public class CirlceIPManager : MonoBehaviour
    {
        public CircleSlider[] IPFields;
        public Button button;
        private string savedIP;
        private string currentIP;
        private int _selectedSliderIndex = -1;


        void Start()
        {
            for (int i = 0; i < IPFields.Length; ++i)
            {
                IPFields[i].uiUpdated.AddListener(OnUpdateIPField);
                int index = i;
                IPFields[i].clicked.AddListener(() => SelectSlider(index));
            }

            button.onClick.AddListener(SaveIP);
        }

        void OnEnable()
        {
            if (ConnectionUtils.GetConfiguredIP() != null)
            {
                savedIP = ConnectionUtils.GetConfiguredIP().ToString();
            }
            else
            {
                savedIP = "0.0.0.0";
            }

            currentIP = savedIP;
            string[] addressParts = currentIP.Split('.');
            for (int i = 0; i < IPFields.Length; ++i)
            {
                IPFields[i].sliderValue = float.Parse(addressParts[i]);
            }
            button.interactable = false;
        }

        /// <summary>
        /// When a ip field updates update the ip and allow to save the ip it is different
        /// </summary>
        void OnUpdateIPField()
        {
            string newIP = "";
            for (int i = 0; i < 3; ++i)
            {
                newIP += IPFields[i].sliderValue + ".";
            }
            currentIP = newIP + IPFields[3].sliderValue;

            if (currentIP == savedIP)
            {
                button.interactable = false;
            }
            else
            {
                button.interactable = true;
            }

        }

        /// <summary>
        /// Saves the ip to the Config and then disables the save button
        /// </summary>
        public void SaveIP()
        {
            savedIP = currentIP;
            ConnectionUtils.SetConfiguredIP(savedIP);
            button.interactable = false;
        }

        /// <summary>
        /// Changes the selected slider
        /// </summary>
        /// <param name="selectedSliderIndex">The index of the selected slider</param>
        void SelectSlider(int selectedSliderIndex)
        {
            _selectedSliderIndex = selectedSliderIndex;

            for (int i = 0; i < IPFields.Length; ++i)
            {
                if (i == selectedSliderIndex) continue;
                IPFields[i].Unselect();
            }
        }

        void OnDisable()
        {
            SelectSlider(-1);
        }

        private Coroutine buttonPressRoutine;

        /// <summary>
        /// Changes the slider value as long as the stick is moved up or down
        /// Up increases the value and down decreases it 
        /// </summary>
        /// <param name="action">The joystick input</param>
        void OnUiStick(InputValue action)
        {
            if (_selectedSliderIndex == -1) return;
            float direction = action.Get<Vector2>().y;
            if (direction == 0)
            {
                if (buttonPressRoutine != null)
                {
                    StopCoroutine(buttonPressRoutine);
                }
            }
            else
            {
                if (buttonPressRoutine != null)
                {
                    StopCoroutine(buttonPressRoutine);
                }
                float roundedValue = (direction > 0.3f) ? 1 : (direction < -0.3f) ? -1 : 0;

                buttonPressRoutine = StartCoroutine(ChangeSliderValue(roundedValue));
            }
        }

        /// <summary>
        /// Changes the slider value of the selected slider over time
        /// </summary>
        /// <param name="direction">The direction in that the value changes</param>
        private IEnumerator ChangeSliderValue(float direction)
        {
            while (true)
            {
                IPFields[_selectedSliderIndex].IncreaseDecreaseValue(direction);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}