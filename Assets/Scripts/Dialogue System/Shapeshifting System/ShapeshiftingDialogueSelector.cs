using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Dialogue_System.ShapeshiftingSystem
{
    public class ShapeshiftingDialogueSelector : MonoBehaviour
    {
        [Tooltip("used for knowing witch dialogue trigger to activate based on the shape of the player"), SerializeField]
        public List<ShapeToDialogueData> XShapeToDialogueDataList;
        
        
        [Tooltip("used for knowing witch dialogue trigger to activate based on the shape of the player")]
        private SerializableDictionaryBase<Shape, DialogueTriggerData> _xShapeToDialogueData;

        [SerializeField] private DialogueTrigger _xDialogueTrigger;

        private SpriteRenderer _xSpriteRenderer;
        private EventTrigger _xEventTrigger;
        private EventTrigger.Entry _xEntry = new();
        
// #if UNITY_EDITOR
//         [Tooltip("used for knowing witch dialogue trigger to activate based on the shape of the player"), SerializeField]
//         public List<ShapeToDialogueData> XShapeToDialogueDataList;
//         public SerializableDictionaryBase<Shape, DialogueTriggerData> XShapeToDialogueData
//         {
//             get => _xShapeToDialogueData;
//             set => _xShapeToDialogueData = value;
//         }
// #endif


        void Start()
        {
            _xDialogueTrigger = GetComponent<DialogueTrigger>();
            _xEventTrigger = GetComponent<EventTrigger>();

            _xEntry.eventID = EventTriggerType.PointerClick;
            _xEntry.callback.AddListener((eventData) => { SelectDialogue(); });
            _xEventTrigger.triggers.Add(_xEntry);

            if (_xShapeToDialogueData.IsUnityNull())
            {
                ListToDictionary();
            }


            Debug.Log($"dictionary length = {_xShapeToDialogueData.Count}");
        }
        public void ListToDictionary()
        {
            _xShapeToDialogueData = new();

            for (int i = 0; i <XShapeToDialogueDataList.Count; i++)
            {
                ShapeToDialogueData data = XShapeToDialogueDataList[i];

                if (!_xShapeToDialogueData.TryAdd(data.XShape, data.XDialogueData))
                    Debug.LogWarning($"the index value of element {i - 1} in the list is the same as another change it or this will be excluded from the map");
            }
        }
        
        private void SelectDialogue()
        {
            foreach (var pair in _xShapeToDialogueData)
            {
                if (pair.Key == ShapeshiftManager.XCurrentShape)
                {
                    _xDialogueTrigger.XDialogues = pair.Value.XDialogueList;
                    _xDialogueTrigger.XDefaultDialogue = pair.Value.XDefaultDialogue;
                    _xDialogueTrigger.StartDialogue();
                    return;
                }
            }

            // if it didn't find anything use the BakoneDefaultDialogue?
            var DT = _xShapeToDialogueData[Shape.BAKONE];

            _xDialogueTrigger.XDialogues = DT.XDialogueList;
            _xDialogueTrigger.XDefaultDialogue = DT.XDefaultDialogue;
            _xDialogueTrigger.StartDialogue();
        }
    }

    [System.Serializable]
    public struct DialogueTriggerData
    {
        public DialogueSO XDefaultDialogue;
        public List<DialogueSO> XDialogueList;
    }
    
    [System.Serializable]
    public struct ShapeToDialogueData
    {
        public Shape XShape;
        public DialogueTriggerData XDialogueData;
    }
//
// #if UNITY_EDITOR
//     [System.Serializable]
//     public struct ShapeToDialogueData
//     {
//         public Shape XShape;
//         public DialogueTriggerData XDialogueData;
//     }
// #endif
}