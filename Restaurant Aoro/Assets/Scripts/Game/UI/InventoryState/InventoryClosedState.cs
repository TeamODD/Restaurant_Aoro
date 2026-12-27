using System;
using UnityEngine;

namespace Game.UI.InventoryState
{
    public sealed class InventoryClosedState : IInventoryState
    {
        public InventoryStateType StateType => InventoryStateType.Closed;
        public bool IsOpen => false;
        public bool IsTransitioning => false;
        public bool CanMoveCamera => true;

        public void Enter(IInventoryStateContext context) { }

        public void Exit(IInventoryStateContext context) { }

        public void Toggle(IInventoryStateContext context, Vector2 openOffset, float duration)
        {
            Open(context, openOffset, duration, null);
        }

        public void Open(IInventoryStateContext context, Vector2 openOffset, float duration, Action onComplete)
        {
            context.TransitionTo(context.OpeningState);
            context.StartOpenAnimation(openOffset, duration, onComplete);
        }

        public void Close(IInventoryStateContext context, float duration, Action onComplete)
        {
            onComplete?.Invoke();
        }

        public void OnAnimationCompleted(IInventoryStateContext context) { }
    }
}
