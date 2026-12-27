namespace Game.Cook.States
{
    public sealed class CookStationCookingState : ICookStationState
    {
        public CookStationStateType StateType => CookStationStateType.Cooking;
        public bool IsCooking => true;

        public void Enter(ICookStationContext context) { }

        public void Exit(ICookStationContext context) { }

        public void HandleClick(ICookStationContext context) { }

        public void StartCooking(ICookStationContext context, float cookingTime) { }

        public void CompleteCooking(ICookStationContext context)
        {
            context.TransitionTo(context.CompletedState);
            context.ApplyCompletedVisuals();
        }

        public void ResetStation(ICookStationContext context)
        {
            context.TransitionTo(context.IdleState);
            context.ResetToIdleVisuals();
        }
    }
}
