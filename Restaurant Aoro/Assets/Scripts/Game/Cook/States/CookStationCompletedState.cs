namespace Game.Cook.States
{
    public sealed class CookStationCompletedState : ICookStationState
    {
        public CookStationStateType StateType => CookStationStateType.Completed;
        public bool IsCooking => false;

        public void Enter(ICookStationContext context) { }

        public void Exit(ICookStationContext context) { }

        public void HandleClick(ICookStationContext context)
        {
            ResetStation(context);
        }

        public void StartCooking(ICookStationContext context, float cookingTime) { }

        public void CompleteCooking(ICookStationContext context) { }

        public void ResetStation(ICookStationContext context)
        {
            context.TransitionTo(context.IdleState);
            context.ResetToIdleVisuals();
        }
    }
}
