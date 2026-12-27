using System;
using UnityEngine;

namespace Game.UI.InventoryState
{
    public sealed class InventoryOpeningState : IInventoryState
    {
        public InventoryStateType StateType => InventoryStateType.Opening;
        public bool IsOpen => true;
        public bool IsTransitioning => true;
        public bool CanMoveCamera => false;

        public void Enter(IInventoryStateContext context) { }

        public void Exit(IInventoryStateContext context) { }

        public void Toggle(IInventoryStateContext context, Vector2 openOffset, float duration)
        {
            Close(context, duration, null);
        }

        public void Open(IInventoryStateContext context, Vector2 openOffset, float duration, Action onComplete)
        {
            context.StartOpenAnimation(openOffset, duration, onComplete);
        }

        public void Close(IInventoryStateContext context, float duration, Action onComplete)
        {
            context.TransitionTo(context.ClosingState);
            context.StartCloseAnimation(duration, onComplete);
        }

        public void OnAnimationCompleted(IInventoryStateContext context)
        {
            context.TransitionTo(context.OpenState);
        }
    }
}
