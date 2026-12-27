using System;
using UnityEngine;

namespace Game.UI.InventoryState
{
    public sealed class InventoryOpenState : IInventoryState
    {
        private const float OffsetEpsilon = 0.01f;

        public InventoryStateType StateType => InventoryStateType.Open;
        public bool IsOpen => true;
        public bool IsTransitioning => false;
        public bool CanMoveCamera => true;

        public void Enter(IInventoryStateContext context) { }

        public void Exit(IInventoryStateContext context) { }

        public void Toggle(IInventoryStateContext context, Vector2 openOffset, float duration)
        {
            Close(context, duration, null);
        }

        public void Open(IInventoryStateContext context, Vector2 openOffset, float duration, Action onComplete)
        {
            if (Vector2.Distance(context.CurrentOffset, openOffset) > OffsetEpsilon)
            {
                context.TransitionTo(context.OpeningState);
                context.StartOpenAnimation(openOffset, duration, onComplete);
                return;
            }

            onComplete?.Invoke();
        }

        public void Close(IInventoryStateContext context, float duration, Action onComplete)
        {
            context.TransitionTo(context.ClosingState);
            context.StartCloseAnimation(duration, onComplete);
        }

        public void OnAnimationCompleted(IInventoryStateContext context) { }
    }
}
