using UnityEngine;
using UnityEngine.InputSystem;

namespace ExPresSXR.Multiplayer.UI.Input
{

    public abstract class ArrowInput : MonoBehaviour
    {
        /// <summary>
        /// Number of characters that have been entered.
        /// </summary>
        protected int enteredCharacters = 0;

        /// <summary>
        /// Maps indexes to the Joystick directions and calls EnterChar with it.
        /// The directions are 0 -> down, 1 -> up, 2 -> right, 3 -> left
        /// </summary>
        /// <param name="action">Joystick direction</param>
        void OnUiStick(InputValue action)
        {
            Vector2 direction = action.Get<Vector2>();

            if (direction.y == 0 && direction.x == 0)
            {
                return;
            }
            else if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                float roundedX = (direction.x > 0.3f) ? 1 : (direction.x < -0.3f) ? -1 : 0;
                if (roundedX == 0) return;
                float code = (1 - roundedX) / 2 + 2;
                EnterChar((int)code);
            }
            else
            {
                float roundedY = (direction.y > 0.3f) ? 1 : (direction.y < -0.3f) ? -1 : 0;
                if (roundedY == 0) return;
                float code = (1 - roundedY) / 2;
                EnterChar((int)code);
            }
        }

        /// <summary>
        /// Resets the input on disable.
        /// </summary>
        void OnDisable()
        {
            Reset();
        }


        /// <summary>
        /// On press of the secondary button on a controller reset the field.
        /// </summary>
        void OnCancel()
        {
            Reset();
        }

        /// <summary>
        /// On press of the primary button delete the last character.
        /// </summary>
        void OnBack()
        {
            DeleteChar();
        }

        /// <summary>
        /// Inserts a character in the iput.
        /// </summary>
        /// <param name="arrowCharIndex">The mapped joystick action as a index.</param>
        protected abstract void EnterChar(int arrowCharIndex);

        /// <summary>
        /// Deletes the last character.
        /// </summary>
        protected abstract void DeleteChar();
        
        /// <summary>
        /// Resets the input.
        /// </summary>
        protected abstract void Reset();
    }
}