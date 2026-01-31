using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ExPresSXR.Multiplayer.Editor.Utility
{
    public class UniversialCreationUtils : MonoBehaviour
    {
        /// <summary>
        /// Creates an <see cref="GameObject"> from a given prefab and adds it under the current selection
        /// </summary>
        /// <param name="path">The object thath should be instantiate.</param>
        /// <returns> A Reference the object that was created or <see langword="null"/> if the prefab was 
        /// not found.</returns>
        public static GameObject InstantiateAndPlaceGameObject(string path, Transform parent = null)
        {
            UnityEngine.Object prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab != null)
            {
                GameObject go = (GameObject)UnityEngine.Object.Instantiate(prefab, parent);

                if (parent == null)
                {
                    Transform goTransform = go.transform;
                    goTransform.position = Vector3.zero;

                    StageUtility.PlaceGameObjectInCurrentStage(go);
                }
                GameObjectUtility.EnsureUniqueNameForSibling(go);

                go.name = prefab.name;

                Undo.RegisterCreatedObjectUndo(go, "Created " + prefab.name);

                Selection.activeGameObject = go;

                GameObjectUtility.EnsureUniqueNameForSibling(go);

                return go;
            }
            else
            {
                Debug.LogError("Prefab not found at: " + path);
            }
            return null;
        }

        public static GameObject PlaceNewObject(GameObject go, Transform parent = null)
        {
            if (parent != null)
            {
                Transform goTransform = go.transform;
                goTransform.parent = parent;
                goTransform.position = Vector3.zero;
            }
            GameObjectUtility.EnsureUniqueNameForSibling(go);

            Undo.RegisterCreatedObjectUndo(go, "Created " + go.name);

            Selection.activeGameObject = go;

            return go;
        }

        
    }
}