using ExPresSXR.Interaction;
using ExPresSXR.Misc;
using ExPresSXR.Multiplayer.InGame.ExhibitionDisplay;
using ExPresSXR.Multiplayer.InGame.Interaction;
using ExPresSXR.Multiplayer.InGame.Multimedia;
using ExPresSXR.Presentation;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace ExPresSXR.Multiplayer.Editor.Utility{
    public class MultiplayerConverter
    {
        public static void ConvertGameObject(GameObject obj)
        {
            if (obj.GetComponent<BaseButton>() != null)
            {
                // The object is a button
                ConvertBaseButton(obj);
            }
            else if (obj.GetComponent<Button>() != null)
            {
                // The object is a Exhibition Display
                ConvertUIButton(obj);
            }
            else if (obj.GetComponent<ExhibitionDisplay>() != null)
            {
                // The object is a Exhibition Display
                ConvertExhibitionDisplay(obj);
            }
            else if (obj.GetComponent<PutBackSocketInteractor>() != null)
            {
                // The object is a Exhibition Display
                ConvertPutBackSocketInteractor(obj);
            }
            else if (obj.GetComponent<AudioSource>() != null || obj.GetComponent<VideoPlayer>() != null)
            {
                // The object is a Exhibition Display
                ConvertMultimedia(obj);
            }
        }

        public static void ConvertMultimedia(GameObject player)
        {
            if (player.GetComponent<AudioSource>() == null && player.GetComponent<VideoPlayer>() == null)
            {
                Debug.Log("This is not a multimedia object");
                return;
            }

            if(player.GetComponent<VideoPlayer>() != null)
            {
                player.AddComponent<VideoSynchronizer>();
            }
            else if(player.GetComponent<AudioSource>() != null)
            {
                player.AddComponent<AudioSynchronizer>();
            }
            else
            {
                Debug.Log("This is not a multimedia object");
            }
        } 

        public static BaseButtonExtention ConvertBaseButton(GameObject button)
        {
            if (button.GetComponent<BaseButton>() == null)
            {
                Debug.Log("This is not a baseButton");
                return null;
            }
            ReplaceComponentWithProps<BaseButton, BaseButtonExtention>(button);
            button.AddComponent<NetworkObject>();
            button.AddComponent<BaseButtonSync>();
            return button.GetComponent<BaseButtonExtention>();
        }

        public static void ConvertUIButton(GameObject button)
        {
            if (button.GetComponent<Button>() == null)
            {
                Debug.Log("This is not a ui button");
                return;
            }
            button.AddComponent<NetworkObject>();
            button.AddComponent<UIButtonSync>();
        }

        public static PutBackSocketInteractorNetwork ConvertPutBackSocketInteractor(GameObject socket)
        {
            if (socket.GetComponent<PutBackSocketInteractor>() == null)
            {
                Debug.Log("This is not a ConvertPutBackSocketInteractor");
                return null;
            }
            ReplaceComponentWithProps<PutBackSocketInteractor, PutBackSocketInteractorNetwork>(socket.gameObject);
            socket.AddComponent<NetworkObject>();
            return socket.GetComponent<PutBackSocketInteractorNetwork>();
        }

        public static void ConvertExhibitionDisplay(GameObject display)
        {
            if (display.GetComponent<ExhibitionDisplay>() == null)
            {
                Debug.Log("This is not a ExhibitionDisplay");
                return;
            }
            ReplaceComponentWithProps<ExhibitionDisplay, ExhibitionDisplayMultiplayer>(display);
            ExhibitionDisplayMultiplayer displayComponent = display.GetComponent<ExhibitionDisplayMultiplayer>();

            // Create the Synchronizer companion object
            display.AddComponent<NetworkObject>();

            display.AddComponent<ExhibitionDisplaySynchronizer>();

            //Convert the buttons
            ConvertUIButton(displayComponent.uiShowInfoButton.gameObject);
            displayComponent.worldShowInfoButton = ConvertBaseButton(displayComponent.worldShowInfoButton.gameObject);

            //Convert Socket
            PutBackSocketInteractor socket = ConvertPutBackSocketInteractor(displayComponent.socket.gameObject);
            SerializedObject serializedDisplay = new SerializedObject(displayComponent);
            SerializedProperty socketProp = serializedDisplay.FindProperty("_socket");
            if (socketProp != null)
            {
                socketProp.objectReferenceValue = socket;
                serializedDisplay.ApplyModifiedProperties();
            }
            
            //Convert Spinner
            ObjectSpinner spinner = displayComponent.socket.GetComponent<ObjectSpinner>();
            if (spinner != null)
            {
                GameObject spinnerObj = spinner.gameObject;
                NetworkTransform transform = spinnerObj.AddComponent<NetworkTransform>();
                transform.SyncPositionX = false;
                transform.SyncPositionY = false;
                transform.SyncPositionZ = false;
                transform.SyncScaleX = false;
                transform.SyncScaleY = false;
                transform.SyncScaleZ = false;
                transform.UseUnreliableDeltas = true;

                ReplaceComponentWithProps<ObjectSpinner, ObjectSpinnerMultiplayer>(spinnerObj);
                displayComponent.spinObject = spinnerObj;
            }

            //Convert audio and video
            ConvertMultimedia(displayComponent.infoVideoPlayer.gameObject);
            ConvertMultimedia(displayComponent.infoAudioSource.gameObject);
        }
        
        private static void ReplaceComponentWithProps<oldClass, newClass>(GameObject target) where oldClass : Component where newClass : Component
        {
            var old = target.GetComponent<oldClass>();
            if (typeof(oldClass).IsAssignableFrom(typeof(newClass)) && old != null)
            {
                SerializedObject serializedOld = new SerializedObject(old);
                serializedOld.Update();

                Object.DestroyImmediate(old);

                var prop = serializedOld.GetIterator();

                var newComp = target.AddComponent<newClass>();
                var serializedNew = new SerializedObject(newComp);

                while (prop.NextVisible(true))
                {
                    if (prop.name == "m_Script") continue;
                    var targetProp = serializedNew.FindProperty(prop.name);
                    if(targetProp!=null){
                        serializedNew.CopyFromSerializedProperty(prop);
                        targetProp.serializedObject.SetIsDifferentCacheDirty();
                    }
                }
                serializedNew.ApplyModifiedProperties();
            }
        }
    }
}