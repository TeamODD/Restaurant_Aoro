using System;
using UnityEngine;

namespace Game.UI.InventoryState
{
    public interface IInventoryState
    {
        InventoryStateType StateType { get; }
        bool IsOpen { get; }
        bool IsTransitioning { get; }
        bool CanMoveCamera { get; }

        void Enter(IInventoryStateContext context);
        void Exit(IInventoryStateContext context);
        void Toggle(IInventoryStateContext context, Vector2 openOffset, float duration);
        void Open(IInventoryStateContext context, Vector2 openOffset, float duration, Action onComplete);
        void Close(IInventoryStateContext context, float duration, Action onComplete);
        void OnAnimationCompleted(IInventoryStateContext context);
    }
}
