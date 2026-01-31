using ExPresSXR.Multiplayer.Manager;
using UnityEditor;

namespace ExPresSXR.Multiplayer.Editor.Editors
{
    [CustomEditor(typeof(ExPresSXRConnectionManager))]
    public class ConnectionManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("General Network Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultIP"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultPort"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("secret"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("connectionTimeout"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("playerPrefab"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("returnMenuIndex"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("gameSceneIndex"), true);

            EditorGUILayout.LabelField("Local Network Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("searchOnServer"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("localNetworkTimeout"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("clientDiscoveryPort"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("serverDiscoveryPort"), true);

            EditorGUILayout.LabelField("Additonal Modules", EditorStyles.boldLabel);
            SerializedProperty voiceChat = serializedObject.FindProperty("enableVoiceChat");
            EditorGUILayout.PropertyField(voiceChat, true);

            if (voiceChat.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("voiceChatPrefab"), true);
                EditorGUI.indentLevel--;
            }

            SerializedProperty simulator = serializedObject.FindProperty("enableXRDeviceSimulator");
            EditorGUILayout.PropertyField(simulator, true);

            if (simulator.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("xRDeviceSimulator"), true);
                EditorGUI.indentLevel--;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}