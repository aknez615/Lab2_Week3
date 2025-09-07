using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SphereBehaviour)), CanEditMultipleObjects]
public class SphereEditor : Editor
{
    public object gameObject;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        serializedObject.Update();
        var size = serializedObject.FindProperty("size");
        EditorGUILayout.PropertyField(size);
        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Select all spheres"))
        {
            var allSpheres = GameObject.FindObjectsOfType<SphereBehaviour>();
            var allSphereGameObjects = allSpheres
                .Select(sphere => sphere.gameObject)
                .ToArray();
            Selection.objects = (Object[])allSphereGameObjects;
        }

        if (GUILayout.Button("Clear selection"))
        {
            Selection.objects = new Object[] { (target as SphereBehaviour).gameObject };
        }

        EditorGUILayout.EndHorizontal();

        using (new EditorGUILayout.HorizontalScope())
        {
            var cachedColor = GUI.backgroundColor;
            GUI.backgroundColor = Color.green;

            if (GUILayout.Button("Disable/Enable all spheres", GUILayout.Height(40)))
            {

                foreach (var sphere in GameObject.FindObjectsOfType<SphereBehaviour>(true))
                {
                    Undo.RecordObject(sphere.gameObject, "Disable/Enable sphere");
                    sphere.gameObject.SetActive(!sphere.gameObject.activeSelf);
                }
            }

            GUI.backgroundColor = cachedColor;
        }

        /*using (var changeScope = new EditorGUI.ChangeCheckScope())
        {
            var temp = EditorGUILayout.Slider("Size", size.floatValue, 0, 10);
            if (changeScope.changed)
            {
                size.floatValue = temp;
            }
        }*/

        if (size.floatValue <= 0)
        {
            EditorGUILayout.HelpBox("Size cannot be less than 0!", MessageType.Warning);
        }

        //EditorGUILayout.HelpBox("Hello!", MessageType.Info);
    }
}
