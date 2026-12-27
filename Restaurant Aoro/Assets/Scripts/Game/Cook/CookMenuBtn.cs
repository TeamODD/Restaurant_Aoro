using System;
using System.Collections;
using Game.Cook.States;
using Game.UI;
using UnityEngine;

namespace Game.Cook
{
    public class CookMenuBtn : SlidingController, ICookStationHost
    {
        public bool IsAvailable => StateType == CookStationStateType.Idle;
        [SerializeField] private DisableOtherObjects disable;
        [SerializeField] private Transform cookingBar;
        [SerializeField] private Animator cookingIndicator;
        [SerializeField] private Sprite cookingSprite, notCookingSprite;
        private Vector3 barOrgScale;
        public Transform backgroundPosition;
        private CookStationStateMachine stateMachine;
        private SpriteRenderer sr;

        public ICookStationState CurrentState => EnsureStateMachine().CurrentState;
        public CookStationStateType StateType => CurrentState.StateType;

        public event Action<ICookStationState, ICookStationState> OnStateChanged
        {
            add => EnsureStateMachine().OnStateChanged += value;
            remove => EnsureStateMachine().OnStateChanged -= value;
        }

        private void Awake()
        {
            EnsureStateMachine();
        }

        private CookStationStateMachine EnsureStateMachine()
        {
            if (stateMachine == null)
                stateMachine = new CookStationStateMachine(this);
            return stateMachine;
        }

        private void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            barOrgScale = cookingBar.localScale;
            cookingBar.gameObject.SetActive(false);
            cookingIndicator.gameObject.SetActive(false);
        }

        public void PrepareCook()
        {
            sr.sprite = cookingSprite;
        }

        public void EndCook()
        {
            EnsureStateMachine().ResetStation();
        }

        public void ResetToIdleVisuals()
        {
            sr.sprite = notCookingSprite;
            cookingBar.gameObject.SetActive(false);
            cookingIndicator.gameObject.SetActive(false);
        }

        public void StartCookingBar(float cookingTime)
        {
            EnsureStateMachine().StartCooking(cookingTime);
        }

        public void ApplyCookingVisuals(float cookingTime)
        {
            PrepareCook();
            cookingBar.gameObject.SetActive(true);
            cookingIndicator.gameObject.SetActive(true);
            CookManager.instance.StartCoroutine(ColorAlpha(cookingIndicator.gameObject));
            cookingIndicator.SetBool("Cooking!", true);
            CookManager.instance.StartCoroutine(ProceedCookingBar(cookingTime));
            CookManager.instance.StartCoroutine(ColorAlpha(cookingBar.gameObject));
        }

        private IEnumerator ColorAlpha(GameObject obj)
        {
            var sr = GetComponent<SpriteRenderer>();

            while (EnsureStateMachine().CurrentState.IsCooking)
            {
                obj.GetComponent<SpriteRenderer>().color = sr.color;
                yield return null;
            }
        }

        private IEnumerator ProceedCookingBar(float cookingTime)
        {
            cookingBar.localScale = new Vector3(0, barOrgScale.y, barOrgScale.z);
            for (int i = 0; i < 100; i++)
            {
                yield return new WaitForSeconds(cookingTime / 100);
                cookingBar.localScale = new Vector3(barOrgScale.x * ((float)i / 100), barOrgScale.y, barOrgScale.z);
            }

            FinishCook();
        }

        private void FinishCook()
        {
            EnsureStateMachine().CompleteCooking();
        }

        public void ApplyCompletedVisuals()
        {
            cookingIndicator.SetBool("Cooking!", false);
        }

        private void OnMouseDown()
        {
            if (UIInputBlocker.IsPointerOverBlockingUI()) return;

            if (CookManager.instance.IsRecipeMode)
            {
                CookManager.instance.SelectRecipeCookSlot(this);
                return;
            }

            EnsureStateMachine().HandleClick();
        }

        public void BeginPrepareFromClick()
        {
            var con = CookManager.instance.PrepareBackground(this);
            if (con) SlideIn(true, () => StartCoroutine(SlideHelper()));
        }

        private IEnumerator SlideHelper()
        {
            yield return new WaitForSeconds(0.5f);

            CookManager.instance.EnterCook();

            yield return null;
        }
    }
}