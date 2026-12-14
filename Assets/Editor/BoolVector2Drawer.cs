using UnityEngine;
using UnityEditor;
using Unity.VisualScripting;

[CustomPropertyDrawer(typeof(BoolVector2))]
public class BoolVector2Drawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // Draw main label like Vector2
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        Rect rectX = new Rect(position.x, position.y, 32, position.height);
        Rect rectY = new Rect(position.x + 32, position.y, 32, position.height);

        // Get actual bool values
        SerializedProperty xProp = property.FindPropertyRelative("x");
        SerializedProperty yProp = property.FindPropertyRelative("y");

        bool xVal = xProp.boolValue;
        bool yVal = yProp.boolValue;

        // Draw checkboxes with label to the left
        xVal = EditorGUI.ToggleLeft(rectX, "X", xVal);
        yVal = EditorGUI.ToggleLeft(rectY, "Y", yVal);

        // Write back to SerializedProperty
        xProp.boolValue = xVal;
        yProp.boolValue = yVal;

        EditorGUI.EndProperty();
    }
}
