using UnityEngine;

namespace Game.UI
{
    public enum UIWorldClickBehavior
    {
        BlockWorldClicks,
        PassThroughToWorld
    }

    public class UIInputBlockRule : MonoBehaviour
    {
        [SerializeField] private UIWorldClickBehavior behavior = UIWorldClickBehavior.PassThroughToWorld;

        public UIWorldClickBehavior Behavior => behavior;

        public void SetBehavior(UIWorldClickBehavior value)
        {
            behavior = value;
        }
    }
}
