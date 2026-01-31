using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.Interaction{
    public class BaseButtonExtention : ExPresSXR.Interaction.BaseButton
    {
        private AudioClip tempPressedSound;
        private AudioClip tempReleasedSound;
        private AudioClip tempToggledDownSound;
        private AudioClip tempToggledUpSound;

        private bool _enableSound = true;
        public bool enableSound
        {
            get
            {
                return _enableSound;
            }
            set
            {
                if (value)
                {
                    if (pressedSound != null)
                    {
                        pressedSound = tempPressedSound;
                    }
                    if (releasedSound != null)
                    {
                        releasedSound = tempReleasedSound;
                    }
                    if (toggledDownSound != null)
                    {
                        toggledDownSound = tempToggledDownSound;
                    }
                    if(toggledUpSound!= null)
                    {
                        toggledUpSound = tempToggledUpSound;
                    }
                }
                else
                {
                    // Store the references
                    tempPressedSound = pressedSound;
                    tempReleasedSound = releasedSound;
                    tempToggledDownSound = toggledDownSound;
                    tempToggledUpSound = toggledUpSound;

                    // Set the sounds to null to disable them
                    pressedSound = null;
                    releasedSound = null;
                    toggledDownSound = null;
                    toggledUpSound = null;
                }
            }
        }
        public void SetPressed()
        {
            _pressed = true;
            if (toggleMode)
            {
                OnTogglePressed.Invoke();
                SetYPosition(_yMin);
            }
            else
            {
                OnPressed.Invoke();
            }
        }

        public void SetReleased()
        {
            _pressed = false;
            if (toggleMode)
            {
                OnToggleReleased.Invoke();
            }
            else
            {
                OnReleased.Invoke();
            }
            SetYPosition(_yMax);
        }
    }
}
