using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExPresSXR.Multiplayer.Demo.MiniGame
{
    public class MultiplayerMiniGameUi : MonoBehaviour
    {
        [SerializeField]
        private Transform ScreenContainer;
        [SerializeField]
        private Image ColorColorPlayer;
        [SerializeField]
        private Image[] ColorColorWinner;
        [SerializeField]
        private TextMeshProUGUI PlayerCountComponent;
        [SerializeField]
        private TextMeshProUGUI PlayerJoinedComponent;
        [SerializeField]
        private TextMeshProUGUI TimerComponent;



        private GameObject CurrentScreen;

        public void SetScreen(string ScreenName)
        {
            if (ScreenContainer == null)
            {
                return;
            }
            foreach (Transform screen in ScreenContainer)
            {
                if (screen.name == ScreenName)
                {
                    SwitchScreen(screen.gameObject);
                    break;
                }
            }
        }

        public void SetColorPlayer(Color color)
        {
            if (ColorColorPlayer == null)
            {
                return;
            }
            ColorColorPlayer.color = color;
        }

        public void SetColorWinner(Color color)
        {
            if (ColorColorWinner == null)
            {
                return;
            }

            foreach (Image image in ColorColorWinner)
            {
                image.color = color;
            }
        }

        public void SetLobbyNumber(int playernumber)
        {
            if (PlayerCountComponent == null)
            {
                return;
            }

            if (playernumber > 1)
            {
                PlayerCountComponent.SetText(
                    $"{playernumber} players");
            }
            else
            {
                PlayerCountComponent.SetText(
                    $"{playernumber} player");
            }
        }

        public void SetLobbyHasJoined(bool joined)
        {
            if (PlayerJoinedComponent == null)
            {
                return;
            }

            PlayerJoinedComponent.SetText(
                $"You have {(joined ? "" : "not ")}joined");
        }

        public void SetTimerText(int seconds)
        {
            if (TimerComponent == null)
            {
                return;
            }

            if (seconds == -1)
            {
                TimerComponent.SetText(
                    $"Not enough Players");
            }
            else
            {
                TimerComponent.SetText(
                    $"Strating in {seconds} Seconds");
            }
        }


        public string GetCurrentScreenName()
        {
            return CurrentScreen.name;
        }

        private void SwitchScreen(GameObject screen)
        {
            if (CurrentScreen != null)
            {
                CurrentScreen.SetActive(false);
            }
            screen.SetActive(true);
            CurrentScreen = screen;
        }

        private void DeactivateScreens()
        {
            foreach (Transform screen in ScreenContainer)
            {
                screen.gameObject.SetActive(false);
            }
        }
    }
}