namespace Game.Cook.States
{
    public sealed class CookIdleState : ICookFlowState
    {
        public CookFlowStateType StateType => CookFlowStateType.Idle;
        public bool IsWorking => false;
        public bool CanPrepare => true;
        public bool CanCook => false;
        public bool CanExit => false;

        public void Enter(ICookFlowContext context) { }

        public void Exit(ICookFlowContext context) { }

        public bool TryPrepare(ICookFlowContext context, CookMenuBtn menuBtn)
        {
            context.TransitionTo(context.EnteringState);
            context.ExecutePrepare(menuBtn);
            return true;
        }

        public void EnterCook(ICookFlowContext context) { }

        public void CompleteEnter(ICookFlowContext context) { }

        public void Cook(ICookFlowContext context) { }

        public void ExitCook(ICookFlowContext context, Item cookItem) { }

        public void CompleteExit(ICookFlowContext context) { }
    }
}
