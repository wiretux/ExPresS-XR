using System.Collections;
using System.Linq;
using ExPresSXR.Multiplayer.UI.Input;
using ExPresSXR.UI.Menu;
using TMPro;
using UnityEngine;

namespace ExPresSXR.Multiplayer.UI.Menu
{
    public class PasswordMenu : ArrowInput
    {
        [SerializeField]
        public string password;

        private void OnValidate()
        {
            string testPassword = password;
            password = string.Concat(password.Where(c => c >= '0' && c <= '3'));
            if (testPassword.Length > password.Length)
            {
                Debug.LogWarning("Only numbers [0-3] are allowed. Where up is 0, down is 1, right is 2 and left is 3");
            }
        }

        [SerializeField]
        public BasicMenuLogic nextMenu;
        [SerializeField]
        public TextMeshProUGUI text;
        protected string currentString = "";

        /// <summary>
        /// Adds a character to the current sring and then handels the changes
        /// </summary>
        /// <param name="arrowCharIndex">The index of the arrow</param>
        protected override void EnterChar(int arrowCharIndex)
        {
            if (enteredCharacters >= password.Length) return;
            currentString += arrowCharIndex;
            enteredCharacters = currentString.Length;
            PrintText();
            ValidatePassword();
        }

        /// <summary>
        /// Deletes the last character
        /// </summary>
        protected override void DeleteChar()
        {
            if (currentString.Length == 0) return;
            currentString = currentString.Remove(currentString.Length-1);
            enteredCharacters = currentString.Length;
            PrintText();
        }

        /// <summary>
        /// Prints the current text
        /// </summary>
        protected void PrintText()
        {
            string outText = currentString;

            //Print the rest with 4 (empty space)
            int emptyToPrint = password.Length - enteredCharacters;
            for (int i = 0; i < emptyToPrint; i++)
            {
                outText = outText + "4";
            }

            text.text = string.Join(" ", outText.ToCharArray());
        }

        /// <summary>
        /// Resets the password field
        /// </summary>
        protected override void Reset()
        {
            enteredCharacters = 0;
            currentString = "";
            PrintText();
        }

        /// <summary>
        /// Checks if the Password is correct and plays an animation
        /// </summary>
        protected void ValidatePassword()
        {
            if (enteredCharacters == password.Length)
            {
                if (password == currentString)
                {
                    StartCoroutine(AcceptAnimation());
                }
                else
                {
                    StartCoroutine(RejectAnimation());

                }
            }
        }

        /// <summary>
        /// Makes the text green for a moment to symbolize success
        /// </summary>
        IEnumerator AcceptAnimation()
        {
            text.color = Color.green;
            yield return new WaitForSeconds(0.5f);
            Reset();
            text.color = Color.white;
            if(nextMenu != null)
            {
                GetComponent<BasicMenuLogic>().GoToMenu(nextMenu);
            }
            else
            {
                Debug.LogWarning("No next Menu set");
            }
        }

        /// <summary>
        /// Makes the text red for a moment and shakes it to symbolize failure
        /// </summary>
        IEnumerator RejectAnimation()
        {
            text.color = Color.red;
            RectTransform rect = text.GetComponent<RectTransform>();
            Vector3 originalPos = rect.localPosition;

            for (int i = 0; i < 10; i++)
            {
                float offsetX = UnityEngine.Random.Range(-5f, 5f);
                rect.localPosition = originalPos + new Vector3(offsetX, 0, 0);
                yield return new WaitForSeconds(0.02f);
            }

            rect.localPosition = originalPos;
            yield return new WaitForSeconds(0.5f);
            Reset();
            text.color = Color.white;
        }

        /// <summary>
        /// If there is no password skip the siput
        /// </summary>
        protected void OnEnable()
        {
            if (password == "")
            {
                if (nextMenu != null)
                {
                    GetComponent<BasicMenuLogic>().GoToMenu(nextMenu);
                }
                else
                {
                    Debug.LogWarning("No next Menu set");
                }
            }
            Reset();
        }
        
        /// <summary>
        /// Cancels the password input and goes back
        /// </summary>
        public void Cancel()
        {
            if (GetComponent<BasicMenuLogic>() != null)
            {
                GetComponent<BasicMenuLogic>().GoBack();
            }
        }
    }
}