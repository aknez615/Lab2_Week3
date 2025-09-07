using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CubeBehaviour)), CanEditMultipleObjects]
public class CubeEditor : Editor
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

        if (GUILayout.Button("Select all cubes"))
        {
            var allCubes = GameObject.FindObjectsOfType<CubeBehaviour>();
            var allCubeGameObjects = allCubes
                .Select(cube => cube.gameObject)
                .ToArray();
            Selection.objects = (Object[])allCubeGameObjects;
        }

        if (GUILayout.Button("Clear selection"))
        {
            Selection.objects = new Object[] { (target as CubeBehaviour).gameObject };
        }

        EditorGUILayout.EndHorizontal();

        using (new EditorGUILayout.HorizontalScope())
        {
            var cachedColor = GUI.backgroundColor;
            GUI.backgroundColor = Color.green;

            if (GUILayout.Button("Disable/Enable all cubes", GUILayout.Height(40)))
            {

                foreach (var cube in GameObject.FindObjectsOfType<CubeBehaviour>(true))
                {
                    Undo.RecordObject(cube.gameObject, "Disable/Enable cube");
                    cube.gameObject.SetActive(!cube.gameObject.activeSelf);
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
