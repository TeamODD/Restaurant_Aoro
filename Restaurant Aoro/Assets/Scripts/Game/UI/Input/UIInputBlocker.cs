using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    public static class UIInputBlocker
    {
        private const float InvisibleAlphaThreshold = 0.001f;

        private static readonly List<RaycastResult> s_raycastResults = new List<RaycastResult>(16);
        private static EventSystem s_cachedEventSystem;
        private static PointerEventData s_pointerEventData;

        public static bool IsPointerOverBlockingUI()
        {
            return IsPointerOverBlockingUI(GetCurrentPointerPosition());
        }

        public static bool IsPointerOverBlockingUI(Vector2 screenPosition)
        {
            if (!RaycastUI(screenPosition))
                return false;

            for (int i = 0; i < s_raycastResults.Count; i++)
            {
                var hit = s_raycastResults[i];
                if (hit.gameObject == null || !hit.gameObject.activeInHierarchy)
                    continue;

                if (!(hit.module is GraphicRaycaster))
                    continue;

                if (!IsVisibleAndRaycastableByCanvasGroups(hit.gameObject))
                    continue;

                if (ShouldBlockWorldClick(hit.gameObject))
                    return true;
            }

            return false;
        }

        public static bool IsPointerOverUI(Transform targetRoot)
        {
            return IsPointerOverUI(targetRoot, GetCurrentPointerPosition());
        }

        public static bool IsPointerOverUI(Transform targetRoot, Vector2 screenPosition)
        {
            if (targetRoot == null)
                return false;

            if (!RaycastUI(screenPosition))
                return false;

            for (int i = 0; i < s_raycastResults.Count; i++)
            {
                var hit = s_raycastResults[i];
                if (hit.gameObject == null || !hit.gameObject.activeInHierarchy)
                    continue;

                if (!(hit.module is GraphicRaycaster))
                    continue;

                if (!IsVisibleAndRaycastableByCanvasGroups(hit.gameObject))
                    continue;

                if (hit.gameObject.transform.IsChildOf(targetRoot))
                    return true;
            }

            return false;
        }

        private static Vector2 GetCurrentPointerPosition()
        {
            if (Input.touchCount > 0)
                return Input.GetTouch(0).position;

            return Input.mousePosition;
        }

        private static bool RaycastUI(Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
                return false;

            if (s_cachedEventSystem != eventSystem || s_pointerEventData == null)
            {
                s_cachedEventSystem = eventSystem;
                s_pointerEventData = new PointerEventData(eventSystem);
            }

            s_pointerEventData.Reset();
            s_pointerEventData.position = screenPosition;

            s_raycastResults.Clear();
            eventSystem.RaycastAll(s_pointerEventData, s_raycastResults);
            return s_raycastResults.Count > 0;
        }

        private static bool IsVisibleAndRaycastableByCanvasGroups(GameObject target)
        {
            Transform current = target.transform;
            while (current != null)
            {
                if (current.TryGetComponent<CanvasGroup>(out var group))
                {
                    if (!group.blocksRaycasts || group.alpha <= InvisibleAlphaThreshold)
                        return false;

                    if (group.ignoreParentGroups)
                        break;
                }

                current = current.parent;
            }

            return true;
        }

        private static bool ShouldBlockWorldClick(GameObject target)
        {
            Transform current = target.transform;
            while (current != null)
            {
                if (current.TryGetComponent<UIInputBlockRule>(out var rule) && rule.isActiveAndEnabled)
                    return rule.Behavior == UIWorldClickBehavior.BlockWorldClicks;

                current = current.parent;
            }

            return true;
        }
    }
}
