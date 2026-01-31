using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace ExPresSXR.Multiplayer.Demo.MiniGame
{
    public class MultiplayerMinigameJoystick : XRGrabInteractable
    {
        public float boundery = 1f;
        public Vector3 OrientationSource;
        float maxSpeed = 10f;
        Rigidbody rb;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            if (isSelected && OrientationSource != null)
            {
                Vector3 currentPosition = transform.position;
                Vector3 flatPosition = new Vector3(currentPosition.x, OrientationSource.y, currentPosition.z);

                if (Vector3.Distance(OrientationSource, flatPosition) > boundery)
                {
                    Vector3 directionFromCenter = (flatPosition - OrientationSource).normalized;

                    Vector3 newPosition = OrientationSource + directionFromCenter * boundery;

                    transform.position = new Vector3(newPosition.x, currentPosition.y, newPosition.z);
                }
            }

        }

        void Update()
        {
            if (OrientationSource == null)
            {
                return;
            }
            // Only run this logic if the object is not currently selected
            if (!isSelected && rb != null)
            {
                Vector3 currentPosition = transform.position;
                Vector3 flatPosition = new Vector3(currentPosition.x, OrientationSource.y, currentPosition.z);

                if (Vector3.Distance(OrientationSource, flatPosition) > boundery)
                {
                    Vector3 directionFromCenter = (flatPosition - OrientationSource).normalized;

                    Vector3 newPosition = OrientationSource + directionFromCenter * boundery;

                    transform.position = new Vector3(newPosition.x, currentPosition.y, newPosition.z);

                    //Reflect the velocity for a bounce effect
                    Vector3 reflectedVelocity = Vector3.Reflect(rb.velocity, directionFromCenter);

                    rb.velocity = Vector3.ClampMagnitude(reflectedVelocity, maxSpeed);
                }
            }
            else
            {
                rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);
            }
        }
    }
}