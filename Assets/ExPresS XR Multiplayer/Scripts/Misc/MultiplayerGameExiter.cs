using System.Collections;
using System.Collections.Generic;
using ExPresSXR.Misc;
using ExPresSXR.Multiplayer.Manager;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.Misc
{
    public class MultiplayerGameExiter : GameExiter
    {
        public new void QuitGame()
        {
            if (exitType == ExitType.QuitGame || exitType == ExitType.QuitGameNoFade)
            {
                ExPresSXRConnectionManager.Singelton.Stop(true);
                base.QuitGame();
            }
            else
            {
                Debug.LogWarning("Not Implemented yet");
            }
        }
    }
}