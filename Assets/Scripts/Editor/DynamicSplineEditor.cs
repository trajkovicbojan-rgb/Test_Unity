using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DynamicSpline))]
public class DynamicSplineEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DynamicSpline spline = (DynamicSpline)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Path Points", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "First and last knots stay locked to Source and Destination. " +
            "Add points between them, then move the middle knots with the Spline tool in the Scene view.",
            MessageType.Info);

        EditorGUILayout.LabelField("Point Count", spline.PointCount.ToString());

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Point In Middle"))
            spline.AddPointInMiddle();

        if (GUILayout.Button("Add After Insert Index"))
            spline.AddPointAfterInsertIndex();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Remove Last Middle Point"))
            spline.RemoveLastMiddlePoint();

        if (GUILayout.Button("Clear Middle Points"))
            spline.ClearMiddlePoints();
        EditorGUILayout.EndHorizontal();
    }
}
