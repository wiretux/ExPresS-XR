using ExPresSXR.Misc;
using Unity.Netcode;
using UnityEngine;

namespace ExPresSXR.Multiplayer.InGame.ExhibitionDisplay
{
    public class ObjectSpinnerMultiplayer : ObjectSpinner
    {
        override protected void Update()
        {
            // Fix in networkless context
            if (NetworkManager.Singleton == null)
            {
                base.Update();
                return;
            }

            // Allow only Server to modify the position and rotation            
            if (!paused && NetworkManager.Singleton.IsServer)
            {
                transform.Rotate(speed * Time.deltaTime * rotationAxis);
            }
        }
    }
}
