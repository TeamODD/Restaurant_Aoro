using System;

namespace Game.Cook.States
{
    public sealed class CookFlowStateMachine : ICookFlowContext
    {
        private readonly ICookFlowHost host;

        public ICookFlowState IdleState { get; }
        public ICookFlowState EnteringState { get; }
        public ICookFlowState ActiveState { get; }
        public ICookFlowState ExitingState { get; }

        public ICookFlowState CurrentState { get; private set; }

        public event Action<ICookFlowState, ICookFlowState> OnStateChanged;

        public CookFlowStateMachine(ICookFlowHost host)
        {
            this.host = host ?? throw new ArgumentNullException(nameof(host));

            IdleState = new CookIdleState();
            EnteringState = new CookEnteringState();
            ActiveState = new CookActiveState();
            ExitingState = new CookExitingState();

            CurrentState = IdleState;
            CurrentState.Enter(this);
        }

        public bool TryPrepare(CookMenuBtn menuBtn)
        {
            return CurrentState.TryPrepare(this, menuBtn);
        }

        public void EnterCook()
        {
            CurrentState.EnterCook(this);
        }

        public void CompleteEnter()
        {
            CurrentState.CompleteEnter(this);
        }

        public void Cook()
        {
            CurrentState.Cook(this);
        }

        public void ExitCook(Item cookItem)
        {
            CurrentState.ExitCook(this, cookItem);
        }

        public void CompleteExit()
        {
            CurrentState.CompleteExit(this);
        }

        public void TransitionTo(ICookFlowState nextState)
        {
            if (nextState == null || ReferenceEquals(CurrentState, nextState))
                return;

            var previousState = CurrentState;
            previousState.Exit(this);
            CurrentState = nextState;
            CurrentState.Enter(this);
            OnStateChanged?.Invoke(previousState, CurrentState);
        }

        public void ExecutePrepare(CookMenuBtn menuBtn)
        {
            host.ExecutePrepare(menuBtn);
        }

        public void ExecuteEnterCook()
        {
            host.ExecuteEnterCook();
        }

        public void ExecuteCook()
        {
            host.ExecuteCook();
        }

        public void ExecuteExitCook(Item cookItem)
        {
            host.ExecuteExitCook(cookItem);
        }
    }
}
