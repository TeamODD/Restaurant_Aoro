using System;
using UnityEngine;

namespace Game.UI.InventoryState
{
    public sealed class InventoryStateMachine : IInventoryStateContext
    {
        private readonly IInventoryAnimationHost host;

        public IInventoryState ClosedState { get; }
        public IInventoryState OpeningState { get; }
        public IInventoryState OpenState { get; }
        public IInventoryState ClosingState { get; }

        public IInventoryState CurrentState { get; private set; }
        public Vector2 CurrentOffset => host.CurrentOffset;

        public event Action<IInventoryState, IInventoryState> OnStateChanged;

        public InventoryStateMachine(IInventoryAnimationHost host)
        {
            this.host = host ?? throw new ArgumentNullException(nameof(host));

            ClosedState = new InventoryClosedState();
            OpeningState = new InventoryOpeningState();
            OpenState = new InventoryOpenState();
            ClosingState = new InventoryClosingState();

            CurrentState = ClosedState;
            CurrentState.Enter(this);
        }

        public void Toggle(Vector2 openOffset, float duration)
        {
            CurrentState.Toggle(this, openOffset, duration);
        }

        public void Open(Vector2 openOffset, float duration, Action onComplete = null)
        {
            CurrentState.Open(this, openOffset, duration, onComplete);
        }

        public void Close(float duration, Action onComplete = null)
        {
            CurrentState.Close(this, duration, onComplete);
        }

        public void NotifyAnimationCompleted()
        {
            CurrentState.OnAnimationCompleted(this);
        }

        public void TransitionTo(IInventoryState nextState)
        {
            if (nextState == null || ReferenceEquals(CurrentState, nextState))
                return;

            var previousState = CurrentState;
            previousState.Exit(this);
            CurrentState = nextState;
            CurrentState.Enter(this);
            OnStateChanged?.Invoke(previousState, CurrentState);
        }

        public void StartOpenAnimation(Vector2 openOffset, float duration, Action onComplete)
        {
            host.StartOpenAnimation(openOffset, duration, onComplete);
        }

        public void StartCloseAnimation(float duration, Action onComplete)
        {
            host.StartCloseAnimation(duration, onComplete);
        }
    }
}
