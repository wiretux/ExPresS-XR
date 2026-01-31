using ExPresSXR.Multiplayer.Input;
using UnityEditor;

namespace ExPresSXR.Multiplayer.Editor.Editors
{
    [CustomEditor(typeof(CircleSlider))]
    public class CircleSliderEditor : UnityEditor.Editor
    {
        private bool showReferences = false;
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("General Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_sliderValue"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("maxValue"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("percentage"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("width"), true);


            showReferences = EditorGUILayout.Foldout(showReferences, "Show References");
            if (showReferences)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("sliderfg"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("sliderbg"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("materialFgRef"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("materialBgRef"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("sliderSelector"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("text"), true);
                EditorGUI.indentLevel--;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}