namespace Game.Cook.States
{
    public interface ICookFlowState
    {
        CookFlowStateType StateType { get; }
        bool IsWorking { get; }
        bool CanPrepare { get; }
        bool CanCook { get; }
        bool CanExit { get; }

        void Enter(ICookFlowContext context);
        void Exit(ICookFlowContext context);
        bool TryPrepare(ICookFlowContext context, CookMenuBtn menuBtn);
        void EnterCook(ICookFlowContext context);
        void CompleteEnter(ICookFlowContext context);
        void Cook(ICookFlowContext context);
        void ExitCook(ICookFlowContext context, Item cookItem);
        void CompleteExit(ICookFlowContext context);
    }
}
