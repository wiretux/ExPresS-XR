using System;
using ExPresSXR.Multiplayer.Manager;
using TMPro;
using UnityEngine.UI;

namespace ExPresSXR.Multiplayer.UI.Input
{
    public class ArrowIPManager : ArrowInput
    {
        public TextMeshProUGUI[] IPFields;
        public Button button;
        string currentIP;

        void OnEnable()
        {
            Reset();
            button.interactable = false;

            if (ConnectionUtils.GetConfiguredIP() != null)
            {
                currentIP = ConnectionUtils.GetConfiguredIP().ToString();
            }
            else
            {
                currentIP = "0.0.0.0";
            }
        }

        protected override void EnterChar(int charIndex)
        {
            if (enteredCharacters >= 16) return;
            int field = (int)Math.Floor((double)enteredCharacters / 4);
            int charInField = enteredCharacters % 4;
            char[] text = IPFields[field].text.ToCharArray();
            text[charInField] = charIndex.ToString().ToCharArray()[0];
            IPFields[field].text = new string(text);
            enteredCharacters++;
            if (enteredCharacters == 16)
            {
                if (getIPFromAllFields() != currentIP)
                {
                    button.interactable = true;
                }
            }
        }

        protected override void DeleteChar()
        {
            if (enteredCharacters <= 0) return;
            --enteredCharacters;
            int field = (int)Math.Floor((double)enteredCharacters / 4);
            int charInField = enteredCharacters % 4;
            char[] text = IPFields[field].text.ToCharArray();
            text[charInField] = '4';
            IPFields[field].text = new string(text);
            button.interactable = false;
        }

        /// <summary>
        /// Gets the ip by combining the numbers of all fields
        /// </summary>
        /// <returns>The current ip of the arrow ip manager</returns>
        private string getIPFromAllFields()
        {
            string currentIP = "";
            for (int i = 0; i < 4; i++)
            {
                currentIP += getNumberFromField(IPFields[i].text);
                if (i < 3) currentIP += ".";
            }
            return currentIP;
        }

        /// <summary>
        /// Gets the number value of a input field
        /// </summary>
        /// <param name="field">The input field it should get the number from</param>
        /// <returns>The number value of the input field</returns>
        private string getNumberFromField(string field)
        {
            int[] numbers = Array.ConvertAll(field.ToCharArray(), c => (int)Char.GetNumericValue(c));
            Array.Reverse(numbers);
            int ipNumber = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                ipNumber += (int)(numbers[i] * Math.Pow(4, i));
            }
            return ipNumber.ToString();
        }

        protected override void Reset()
        {
            enteredCharacters = 0;
            button.interactable = false;
            /// reset all ip fields back to empty spaces
            foreach (TextMeshProUGUI field in IPFields)
            {
                field.text = "4444";
            }
        }

        /// <summary>
        /// Saves the ip to the Config and then disables the save button
        /// </summary>
        public void saveIP()
        {
            currentIP = getIPFromAllFields();
            ConnectionUtils.SetConfiguredIP(currentIP);
            button.interactable = false;
        }
    }
}