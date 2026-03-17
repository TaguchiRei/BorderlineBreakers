using UnityEditor;

[CustomEditor(typeof(CardData))]
public class CardDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.PropertyField(serializedObject.FindProperty("CardName"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("CardDesign"));

        SerializedProperty gridProp = serializedObject.FindProperty("grid");

        EditorGUILayout.PropertyField(gridProp);


        EditorGUILayout.EndVertical();

        serializedObject.ApplyModifiedProperties();
    }
}