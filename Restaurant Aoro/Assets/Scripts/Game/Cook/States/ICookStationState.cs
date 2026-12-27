namespace Game.Cook.States
{
    public interface ICookStationState
    {
        CookStationStateType StateType { get; }
        bool IsCooking { get; }

        void Enter(ICookStationContext context);
        void Exit(ICookStationContext context);
        void HandleClick(ICookStationContext context);
        void StartCooking(ICookStationContext context, float cookingTime);
        void CompleteCooking(ICookStationContext context);
        void ResetStation(ICookStationContext context);
    }
}
