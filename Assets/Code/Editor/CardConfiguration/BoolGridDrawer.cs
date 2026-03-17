using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(BoolGrid))]
public class BoolGridDrawer : PropertyDrawer
{
    const int CELL_SIZE = 20;
    const int PADDING = 2;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var widthProp = property.FindPropertyRelative("width");
        var heightProp = property.FindPropertyRelative("height");
        var dataProp = property.FindPropertyRelative("data");

        Rect rect = position;
        rect.height = EditorGUIUtility.singleLineHeight;

        // ラベル
        EditorGUI.LabelField(rect, label);

        rect.y += rect.height + 2;

        EditorGUI.BeginChangeCheck();

        int newWidth = EditorGUI.IntField(rect, "Width", widthProp.intValue);
        rect.y += rect.height + 2;

        int newHeight = EditorGUI.IntField(rect, "Height", heightProp.intValue);
        rect.y += rect.height + 4;

        if (EditorGUI.EndChangeCheck())
        {
            newWidth = Mathf.Max(1, newWidth);
            newHeight = Mathf.Max(1, newHeight);

            widthProp.intValue = newWidth;
            heightProp.intValue = newHeight;

            dataProp.arraySize = newWidth * newHeight;
        }

        int width = widthProp.intValue;
        int height = heightProp.intValue;

        // グリッド描画
        for (int y = 0; y < height; y++)
        {
            Rect rowRect = new Rect(rect.x, rect.y, position.width, CELL_SIZE);

            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;

                if (index >= dataProp.arraySize)
                    continue;

                var cell = dataProp.GetArrayElementAtIndex(index);

                Rect cellRect = new Rect(
                    rowRect.x + x * (CELL_SIZE + PADDING),
                    rowRect.y,
                    CELL_SIZE,
                    CELL_SIZE
                );

                cell.boolValue = EditorGUI.Toggle(cellRect, cell.boolValue);
            }

            rect.y += CELL_SIZE + PADDING;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var heightProp = property.FindPropertyRelative("height");

        int height = Mathf.Max(1, heightProp.intValue);

        // label + width + height + padding + grid
        return EditorGUIUtility.singleLineHeight * 3
               + 8
               + (height * (CELL_SIZE + PADDING));
    }
}