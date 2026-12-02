using Misc;

namespace Dialogue_System.ShapeshiftingSystem
{
    public class ShapeshiftManager
    {
        private static Shape _xCurrentShape;

        public static Shape XCurrentShape
        {
            get { return _xCurrentShape; }
            set
            {
                _xCurrentShape = value;
                GameManager.Instance.XShapeshiftEventBus.TriggerEvent(ShapeshiftEventList.ON_SHAPE_CHANGED);
            }
        }
    }

    [System.Serializable]
    public enum Shape
    {
        BAKONE,  // 0
        ELEANOR, // 1
        GATTONE, // 2
        GASTON,  // 3
        IKE,     // 4
        KERITH,  // 5
        LYNN,    // 6
        RHINA,   // 7
        ULDON,   // 8
    }
}