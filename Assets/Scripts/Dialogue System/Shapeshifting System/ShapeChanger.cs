using TMPro;
using UnityEngine;

namespace Dialogue_System.ShapeshiftingSystem
{
    public class ShapeChanger : MonoBehaviour
    {
        [SerializeField] TMP_Dropdown _xDropdown;
        [SerializeField] private Shape _xShape;

        private void Start()
        {
            if (!_xDropdown) // is null
                _xDropdown = GetComponent<TMP_Dropdown>();
        }

        public void ChangeShape()
        {
            ShapeshiftManager.XCurrentShape = (Shape)_xDropdown.value ;
        }
    }
}