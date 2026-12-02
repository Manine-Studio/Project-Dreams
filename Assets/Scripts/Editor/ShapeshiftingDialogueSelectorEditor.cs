using System.Collections.Generic;
using Dialogue_System.ShapeshiftingSystem;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    /// <summary>
    /// in this class i'm making exposing a list made out of ShapeToDialogueData so that i can populate the dictionary _xShapeToDialogueData 
    /// </summary>
    [CustomEditor(typeof(ShapeshiftingDialogueSelector)), CanEditMultipleObjects]
    public class ShapeshiftingDialogueSelectorEditor : UnityEditor.Editor
    {
//         public override void OnInspectorGUI()
//         {
//             ShapeshiftingDialogueSelector shapeshiftSelector = (ShapeshiftingDialogueSelector)target;
//
//             EditorGUILayout.PropertyField(serializedObject.FindProperty("XShapeToDialogueDataList"));
//
//             GUILayout.BeginHorizontal();
//             GUILayout.FlexibleSpace();
//             if (GUILayout.Button("SaveAllToDictionary", GUILayout.MaxWidth(500), GUILayout.MinWidth(300)))
//             {
//                 shapeshiftSelector.XShapeToDialogueData =  ToDictionary(shapeshiftSelector);
//                 Debug.Log($"dictionary length = {shapeshiftSelector.XShapeToDialogueData.Count}");
//             }
//             GUILayout.FlexibleSpace();
//             GUILayout.EndHorizontal();
//
//             serializedObject.ApplyModifiedProperties();
//
// // ---------------------------------------------------------------------------------------------------------------------
//         }
//
//         public SerializableDictionaryBase<Shape, DialogueTriggerData> ToDictionary(ShapeshiftingDialogueSelector shapeshift)
//         {
//             shapeshift.XShapeToDialogueData = new();
//
//             SerializableDictionaryBase<Shape, DialogueTriggerData> map = new();
//
//             for (int i = 0; i < shapeshift.XShapeToDialogueDataList.Count; i++)
//             {
//                 ShapeToDialogueData data = shapeshift.XShapeToDialogueDataList[i];
//
//                 if (!map.TryAdd(data.XShape, data.XDialogueData))
//                     Debug.LogWarning($"the index value of element {i - 1} in the list is the same as another change it or this will be excluded from the map");
//             }
//
//             return map;
//         }
    }
}