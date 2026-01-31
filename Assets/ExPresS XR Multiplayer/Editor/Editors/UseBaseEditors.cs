using UnityEditor;
using ExPresSXR.Multiplayer.InGame.ExhibitionDisplay;
using ExPresSXR.Multiplayer.InGame.Interaction;
using ExPresSXR.Multiplayer.InGame.Picture;

namespace ExPresSXR.Multiplayer.Editor
{
    [CustomEditor(typeof(BaseButtonExtention))]
    [CanEditMultipleObjects]
    public class BaseButtonExtentionEditor : ExPresSXR.Editor.Editors.BaseButtonEditor { }

    [CustomEditor(typeof(ExhibitionDisplayMultiplayer))]
    [CanEditMultipleObjects]
    public class ExhibitionDisplayMultiplayerEditor : ExPresSXR.Editor.Editors.ExhibitionDisplayEditor { }

    [CustomEditor(typeof(PutBackSocketInteractorNetwork))]
    [CanEditMultipleObjects]
    public class PutBackSocketInteractorNetworkEditor : ExPresSXR.Editor.Editors.PutBackSocketInteractorEditor { }

    [CustomEditor(typeof(NetworkPictureScroller))]
    [CanEditMultipleObjects]
    public class NetworkPictureScrollerEditor : ExPresSXR.Editor.Editors.PictureScrollViewerEditor { }

}