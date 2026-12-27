using System;
using UnityEngine;

namespace Game.UI.InventoryState
{
    public interface IInventoryAnimationHost
    {
        Vector2 CurrentOffset { get; }
        void StartOpenAnimation(Vector2 openOffset, float duration, Action onComplete);
        void StartCloseAnimation(float duration, Action onComplete);
    }

    public interface IInventoryStateContext
    {
        Vector2 CurrentOffset { get; }
        IInventoryState ClosedState { get; }
        IInventoryState OpeningState { get; }
        IInventoryState OpenState { get; }
        IInventoryState ClosingState { get; }

        void TransitionTo(IInventoryState nextState);
        void StartOpenAnimation(Vector2 openOffset, float duration, Action onComplete);
        void StartCloseAnimation(float duration, Action onComplete);
    }
}
