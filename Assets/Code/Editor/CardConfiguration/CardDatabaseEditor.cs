using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(CardDatabase))]
public class CardDatabaseEditor : Editor
{
    private ReorderableList list;

    private void OnEnable()
    {
        SerializedProperty cardsProp = serializedObject.FindProperty("cards");

        list = new ReorderableList(serializedObject, cardsProp, true, true, true, true);

        // ヘッダー
        list.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(rect, "Cards");
        };

        // 各要素の高さ
        list.elementHeightCallback = index =>
        {
            SerializedProperty element = cardsProp.GetArrayElementAtIndex(index);

            float height = 0;

            height += EditorGUIUtility.singleLineHeight; // CardName
            height += EditorGUIUtility.singleLineHeight; // CardDesign
            height += EditorGUI.GetPropertyHeight(element.FindPropertyRelative("grid"), true);

            return height + 10;
        };

        // 各要素描画
        list.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            SerializedProperty element = cardsProp.GetArrayElementAtIndex(index);

            rect.y += 2;

            float line = EditorGUIUtility.singleLineHeight;

            // CardName
            var nameProp = element.FindPropertyRelative("CardName");
            EditorGUI.PropertyField(
                new Rect(rect.x, rect.y, rect.width, line),
                nameProp
            );
            rect.y += line + 2;

            // CardDesign
            var designProp = element.FindPropertyRelative("CardDesign");
            EditorGUI.PropertyField(
                new Rect(rect.x, rect.y, rect.width, line),
                designProp
            );
            rect.y += line + 2;

            // BoolGrid（Drawerに任せる）
            var gridProp = element.FindPropertyRelative("grid");

            float gridHeight = EditorGUI.GetPropertyHeight(gridProp, true);

            EditorGUI.PropertyField(
                new Rect(rect.x, rect.y, rect.width, gridHeight),
                gridProp,
                true
            );
        };
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        list.DoLayoutList();
        serializedObject.ApplyModifiedProperties();
    }
}