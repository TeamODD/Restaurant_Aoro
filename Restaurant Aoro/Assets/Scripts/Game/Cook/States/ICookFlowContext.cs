namespace Game.Cook.States
{
    public interface ICookFlowHost
    {
        void ExecutePrepare(CookMenuBtn menuBtn);
        void ExecuteEnterCook();
        void ExecuteCook();
        void ExecuteExitCook(Item cookItem);
    }

    public interface ICookFlowContext
    {
        ICookFlowState IdleState { get; }
        ICookFlowState EnteringState { get; }
        ICookFlowState ActiveState { get; }
        ICookFlowState ExitingState { get; }

        void TransitionTo(ICookFlowState nextState);
        void ExecutePrepare(CookMenuBtn menuBtn);
        void ExecuteEnterCook();
        void ExecuteCook();
        void ExecuteExitCook(Item cookItem);
    }
}
