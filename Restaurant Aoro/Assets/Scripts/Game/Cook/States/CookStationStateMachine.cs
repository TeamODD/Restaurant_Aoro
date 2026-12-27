using System;

namespace Game.Cook.States
{
    public sealed class CookStationStateMachine : ICookStationContext
    {
        private readonly ICookStationHost host;

        public ICookStationState IdleState { get; }
        public ICookStationState CookingState { get; }
        public ICookStationState CompletedState { get; }

        public ICookStationState CurrentState { get; private set; }

        public event Action<ICookStationState, ICookStationState> OnStateChanged;

        public CookStationStateMachine(ICookStationHost host)
        {
            this.host = host ?? throw new ArgumentNullException(nameof(host));

            IdleState = new CookStationIdleState();
            CookingState = new CookStationCookingState();
            CompletedState = new CookStationCompletedState();

            CurrentState = IdleState;
            CurrentState.Enter(this);
        }

        public void HandleClick()
        {
            CurrentState.HandleClick(this);
        }

        public void StartCooking(float cookingTime)
        {
            CurrentState.StartCooking(this, cookingTime);
        }

        public void CompleteCooking()
        {
            CurrentState.CompleteCooking(this);
        }

        public void ResetStation()
        {
            CurrentState.ResetStation(this);
        }

        public void TransitionTo(ICookStationState nextState)
        {
            if (nextState == null || ReferenceEquals(CurrentState, nextState))
                return;

            var previousState = CurrentState;
            previousState.Exit(this);
            CurrentState = nextState;
            CurrentState.Enter(this);
            OnStateChanged?.Invoke(previousState, CurrentState);
        }

        public void BeginPrepareFromClick()
        {
            host.BeginPrepareFromClick();
        }

        public void ApplyCookingVisuals(float cookingTime)
        {
            host.ApplyCookingVisuals(cookingTime);
        }

        public void ApplyCompletedVisuals()
        {
            host.ApplyCompletedVisuals();
        }

        public void ResetToIdleVisuals()
        {
            host.ResetToIdleVisuals();
        }
    }
}
