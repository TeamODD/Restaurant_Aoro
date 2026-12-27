using Game.UI;
using UnityEngine;

namespace Game.Cook
{
    public class CookTypeBtn: MonoBehaviour
    {
        [SerializeField] private CookType cookType;

        private void OnMouseDown()
        {
            if (UIInputBlocker.IsPointerOverBlockingUI()) return;

            Debug.Log($"[CookTypeBtn] Changing Cook Type to {cookType}.");
            CookManager.instance.cookType = cookType;
        }
    }
}