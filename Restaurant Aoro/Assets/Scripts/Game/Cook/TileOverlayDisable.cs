using System.Collections;
using Game.UI;
using UnityEngine;

namespace Game.Cook
{
    public class TileOverlayDisable: DisableOtherObjects
    {
        public override void OnMouseDown()
        {
            if (UIInputBlocker.IsPointerOverBlockingUI()) return;

            base.OnMouseDown();
            CookManager.instance.ResetTileSortOrder();
            StartCoroutine(Disable());
        }

        private IEnumerator Disable()
        {
            yield return new WaitForSeconds(0.1f);
            CookManager.instance.ResetCookTileOnHold();
        }
    }
}