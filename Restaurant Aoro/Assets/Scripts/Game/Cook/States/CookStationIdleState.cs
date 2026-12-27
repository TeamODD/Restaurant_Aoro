namespace Game.Cook.States
{
    public sealed class CookStationIdleState : ICookStationState
    {
        public CookStationStateType StateType => CookStationStateType.Idle;
        public bool IsCooking => false;

        public void Enter(ICookStationContext context) { }

        public void Exit(ICookStationContext context) { }

        public void HandleClick(ICookStationContext context)
        {
            context.BeginPrepareFromClick();
        }

        public void StartCooking(ICookStationContext context, float cookingTime)
        {
            context.TransitionTo(context.CookingState);
            context.ApplyCookingVisuals(cookingTime);
        }

        public void CompleteCooking(ICookStationContext context) { }

        public void ResetStation(ICookStationContext context)
        {
            context.ResetToIdleVisuals();
        }
    }
}
