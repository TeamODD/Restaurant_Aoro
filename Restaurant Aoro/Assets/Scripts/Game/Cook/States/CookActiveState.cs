namespace Game.Cook.States
{
    public sealed class CookActiveState : ICookFlowState
    {
        public CookFlowStateType StateType => CookFlowStateType.Active;
        public bool IsWorking => false;
        public bool CanPrepare => false;
        public bool CanCook => true;
        public bool CanExit => true;

        public void Enter(ICookFlowContext context) { }

        public void Exit(ICookFlowContext context) { }

        public bool TryPrepare(ICookFlowContext context, CookMenuBtn menuBtn)
        {
            return false;
        }

        public void EnterCook(ICookFlowContext context) { }

        public void CompleteEnter(ICookFlowContext context) { }

        public void Cook(ICookFlowContext context)
        {
            context.ExecuteCook();
        }

        public void ExitCook(ICookFlowContext context, Item cookItem)
        {
            context.TransitionTo(context.ExitingState);
            context.ExecuteExitCook(cookItem);
        }

        public void CompleteExit(ICookFlowContext context) { }
    }
}
