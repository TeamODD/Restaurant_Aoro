using System;
using Game.Cook;
using Game.UI;
using UnityEngine;

public class CookBtn : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (UIInputBlocker.IsPointerOverBlockingUI()) return;

        CookManager.instance.Cook();
    }
}
