namespace Game.Cook.States
{
    public interface ICookStationHost
    {
        void BeginPrepareFromClick();
        void ApplyCookingVisuals(float cookingTime);
        void ApplyCompletedVisuals();
        void ResetToIdleVisuals();
    }

    public interface ICookStationContext
    {
        ICookStationState IdleState { get; }
        ICookStationState CookingState { get; }
        ICookStationState CompletedState { get; }

        void TransitionTo(ICookStationState nextState);
        void BeginPrepareFromClick();
        void ApplyCookingVisuals(float cookingTime);
        void ApplyCompletedVisuals();
        void ResetToIdleVisuals();
    }
}
