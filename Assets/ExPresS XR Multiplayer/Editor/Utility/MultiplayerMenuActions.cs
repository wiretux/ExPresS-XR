using ExPresSXR.Editor.Utility;
using ExPresSXR.Multiplayer.InGame.Multimedia;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;

namespace ExPresSXR.Multiplayer.Editor.Utility{
    public class MultiplayerMenuActions
    {
        /// Only the Options are enabled here that are possible to convert

        //Sockets
        /*[MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Socket Interactors/Highlightable")]
        public static void CreateHighlightableSocketInteractor(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Socket Interactors/Highlightable Socket Interactor");
        }*/

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Socket Interactors/Put Back")]
        public static void CreatePutBackSocketInteractor(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Socket Interactors/Put Back Socket Interactor");
        }

        /*[MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Socket Interactors/Tag Check")]
        public static void CreateTagCheckSocketInteractor(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Socket Interactors/Tag Check Socket Interactor");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Socket Interactors/Object Check")]
        public static void CreateObjectCheckSocketInteractor(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Socket Interactors/Object Check Socket Interactor");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Socket Interactors/Tag Check Submit")]
        public static void CreateTagCheckSubmitSocketInteractor(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Socket Interactors/Tag Check Submit Socket Interactor");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Socket Interactors/Object Submit")]
        public static void CreateObjectCheckSubmitSocketInteractor(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Socket Interactors/Object Submit Socket Interactor");
        }*/

        // Ranges
        /*
        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Lever")]
        public static void CreateLeverInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Lever");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider")]
        public static void CreateSliderInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Pullback Slider")]
        public static void CreatePullbackSliderInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Pullback Slider");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Joystick")]
        public static void CreatePullbackJoystickInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Joystick");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Turn Knob")]
        public static void CreatePullbackTurnKnobInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Turn Knob");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Screw")]
        public static void CreateScrewInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Screw");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Nut Screw")]
        public static void CreateNutScrewInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Nut Screw");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Fly Nut Screw")]
        public static void CreateFlyNutScrewInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Fly Nut Screw");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider 2D Square Individual")]
        public static void CreateSlider2DSquareIndividualInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider 2D Square Individual");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider 2D Square")]
        public static void CreateSlider2DSquareInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider 2D Square");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider 2D Round")]
        public static void CreateSlider2DRoundInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider 2D Round");
        }


        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider 3D Cubic")]
        public static void CreateSlider3DSquareCubicInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider 3D Cubic");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider 3D Spherical")]
        public static void CreateSlider3DSphericalInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider 3D Spherical");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Value Range Interactables/Slider 3D Direction")]
        public static void CreateSlider3DDirectionInteractable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Value Range Interactables/Slider 3D Direction");
        }*/

        //Button

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Button Empty Text")]
        public static void CreateBaseButtonEmptyText(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Empty Text");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Empty")]
        public static void CreateBaseButtonEmpty(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Empty");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Round Square Text")]
        public static void CreateBaseButtonRoundSquareText(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Round Square Text");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Round Square")]
        public static void CreateBaseButtonRoundSquare(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Round Square");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Round Text")]
        public static void CreateBaseButtonRoundText(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Round Text");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Round")]
        public static void CreateBaseButtonRound(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Round");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Square Text")]
        public static void CreateBaseButtonSquareText(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Square Text");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Interaction/Buttons/Base Button Square")]
        public static void CreateBaseButtonSquare(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Interaction/Buttons/Base Button Square");
        }

        //Menu
        [MenuItem("GameObject/ExPresS XR Multiplayer/UI/Misc/Main Menu UI")]
        static void CreateMainMenuUI(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "UI/Main Menu UI");
        }

        // Exhibition Displays
        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Exhibition Displays/Object")]
        static void CreateExhibitionDisplayObject(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Exhibition Displays/Exhibition Display - Object");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Exhibition Displays/Object Small")]
        static void CreateExhibitionDisplayObjectSmall(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Exhibition Displays/Exhibition Display - Object Small");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Exhibition Displays/Image")]
        static void CreateExhibitionDisplayImage(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Exhibition Displays/Exhibition Display - Image");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Exhibition Displays/Info Stand")]
        static void CreateExhibitionDisplayInfoStand(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Exhibition Displays/Exhibition Display - Info Stand");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Exhibition Displays/Empty")]
        static void CreateExhibitionDisplayEmpty(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Exhibition Displays/Exhibition Display - Empty");
        }

        // Picture Presentation
        /*
        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Pictures/Picture Scroll Viewer")]
        static void CreatePictureScrollViewer(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Pictures/Picture Scroll Viewer");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Pictures/Picture Scroll Viewer Table")]
        static void CreatePictureScrollViewerTable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Pictures/Picture Scroll Viewer Table");
        }


        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Pictures/Polaroids Table")]
        static void CreatePolaroidsTable(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Pictures/Polaroids Table");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Presentation/Pictures/Picture Wall")]
        static void CreatePictureWall(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Presentation/Pictures/Picture Wall");
        }*/

        [MenuItem("GameObject/ExPresS XR Multiplayer/Multiplayer/ExPresS XR Connection Manager")]
        static void CreateConnectionManager(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Multiplayer/ExPresS XR Connection Manager");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Multimedia/Synchronized Audio Player")]
        static void CreateSynchronizedAudioPlayer(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Multimedia/Synchronized Audio Player");
        }

        [MenuItem("GameObject/ExPresS XR Multiplayer/Multimedia/Synchronized Video Player")]
        static void CreateSynchronizedVideoPlayer(MenuCommand menuCommand)
        {
            InstantiateGameObjectAtContextTransform(menuCommand, "Multimedia/Synchronized Video Player");
        }

        private static void InstantiateGameObjectAtContextTransform(MenuCommand menuCommand, string prefabName)
        {
            Transform parent = CreationUtils.GetContextTransform(menuCommand);

            if (prefabName == "UI/Main Menu UI")
            {
                // Some Objects are komplex and have their own prefab
                string assetPath = "Assets/ExPresS XR Multiplayer/Prefabs/Multiplayer Main Menu UI.prefab";
                UniversialCreationUtils.InstantiateAndPlaceGameObject(assetPath);
            }
            else if (prefabName == "Multiplayer/ExPresS XR Connection Manager")
            {
                string assetPath = "Assets/ExPresS XR Multiplayer/Prefabs/ExPresS XR Connection Manager.prefab";
                UniversialCreationUtils.InstantiateAndPlaceGameObject(assetPath);
            }
            else if (prefabName == "Multimedia/Synchronized Audio Player")
            {
                GameObject go = new GameObject("Synchronized Audio Player");
                go.AddComponent<AudioSource>();
                go.AddComponent<NetworkObject>();
                go.AddComponent<AudioSynchronizer>();
                UniversialCreationUtils.PlaceNewObject(go, parent);
            }
            else if (prefabName == "Multimedia/Synchronized Video Player")
            {
                GameObject go = new GameObject("Synchronized Video Player");
                go.AddComponent<VideoPlayer>();
                go.AddComponent<NetworkObject>();
                go.AddComponent<VideoSynchronizer>();
                UniversialCreationUtils.PlaceNewObject(go, parent);
            }
            else
            {
                GameObject obj = CreationUtils.InstantiateAndPlaceGameObject(prefabName, parent);
                // Other Objects can simply be converted
                MultiplayerConverter.ConvertGameObject(obj);
            }
        }
    }
}
