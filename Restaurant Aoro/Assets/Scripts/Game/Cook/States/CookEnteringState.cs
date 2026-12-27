namespace Game.Cook.States
{
    public sealed class CookEnteringState : ICookFlowState
    {
        public CookFlowStateType StateType => CookFlowStateType.Entering;
        public bool IsWorking => true;
        public bool CanPrepare => false;
        public bool CanCook => false;
        public bool CanExit => false;

        public void Enter(ICookFlowContext context) { }

        public void Exit(ICookFlowContext context) { }

        public bool TryPrepare(ICookFlowContext context, CookMenuBtn menuBtn)
        {
            return false;
        }

        public void EnterCook(ICookFlowContext context)
        {
            context.ExecuteEnterCook();
        }

        public void CompleteEnter(ICookFlowContext context)
        {
            context.TransitionTo(context.ActiveState);
        }

        public void Cook(ICookFlowContext context) { }

        public void ExitCook(ICookFlowContext context, Item cookItem) { }

        public void CompleteExit(ICookFlowContext context) { }
    }
}
