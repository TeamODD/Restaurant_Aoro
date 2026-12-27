using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Cook.States;
using Game.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Cook
{
    public enum CookType
    {
        None,
        UseHeat,
        NonHeat,
    }

    public class CookManager : MonoBehaviour, ICookFlowHost
    {
        public static CookManager instance;

        [SerializeField] private GameObject cooks;
        [SerializeField] private InventoryManager inventoryManager;
        [SerializeField] private ArrowController arrowController;
        [SerializeField] private SlidingController backBtn;
        [SerializeField] private SlidingController[] cookMenuBtns;
        [SerializeField] private FadingController[] cookTypeBtns;
        [SerializeField] private FadingController background;
        [HideInInspector] public CookType cookType = CookType.UseHeat;
        private CookMenuBtn menuBtnOnHold;
        private CookTile cooktileOnHold;
        [SerializeField] private CookTile[] cookTiles;
        [SerializeField] private SlidingController cookBtn;
        [SerializeField] private GameObject tileOverlay;
        private CookFlowStateMachine stateMachine;
        public float cookingTime = 60f;
        [SerializeField] private GradePolicy gradePolicy;

        public ICookFlowState CurrentState => EnsureStateMachine().CurrentState;
        public CookFlowStateType StateType => CurrentState.StateType;

        public event Action<ICookFlowState, ICookFlowState> OnStateChanged
        {
            add => EnsureStateMachine().OnStateChanged += value;
            remove => EnsureStateMachine().OnStateChanged -= value;
        }

        private void Awake()
        {
            EnsureStateMachine();
        }

        private CookFlowStateMachine EnsureStateMachine()
        {
            if (stateMachine == null)
                stateMachine = new CookFlowStateMachine(this);
            return stateMachine;
        }

        private void OnEnable()
        {
            if (instance != null) return;

            instance = this;
        }

        public bool PrepareBackground(CookMenuBtn obj)
        {
            return EnsureStateMachine().TryPrepare(obj);
        }

        public void ExecutePrepare(CookMenuBtn obj)
        {
            menuBtnOnHold = obj;

            foreach (var btn in cookMenuBtns)
            {
                var b = btn.gameObject;
                if (b.name != obj.name)
                {
                    b.GetComponent<FadingController>().FadeOut(false);
                }
                else
                {
                    b.GetComponent<FadingController>().FadeIn(true, () => { background.FadeOut(); });
                    b.GetComponent<BoxCollider2D>().enabled = false;
                }
            }

            inventoryManager.OpenForCooking();
        }

        public void EnterCook()
        {
            EnsureStateMachine().EnterCook();
        }

        public void ExecuteEnterCook()
        {
            var slide = cooks.GetComponent<ISlideIn>();

            cooks.SetActive(true);
            slide.SlideIn(true, () =>
            {
                cookBtn.gameObject.SetActive(true);
                cookBtn.SlideIn(true, () =>
                {
                    // foreach (var cookTypeBtn in cookTypeBtns)
                    // {
                    //     cookTypeBtn.gameObject.SetActive(true);
                    //     cookTypeBtn.FadeIn(true, () => );
                    // }
                    EnsureStateMachine().CompleteEnter();
                });
                inventoryManager.EnableDrag();
            });

            arrowController.MoveArrowsOutOfScreen();
            backBtn.SlideIn(true);
        }

        public void AddIngredientToCookTile(CookTile obj, bool activeOverlay = true)
        {
            tileOverlay.SetActive(activeOverlay);
            cooktileOnHold = obj;
        }

        public void ResetTileSortOrder()
        {
            foreach (var tile in cookTiles) {
                tile.GetComponent<SpriteRenderer>().sortingOrder = 5;
            }
        }
        
        public void IngredientAddedToCookTile(ItemSlotUI item)
        {
            if (!cooktileOnHold || item.item_.ItemType != ItemType.Ingredient) return;

            var destroy = cooktileOnHold.AddItem(item.item_);
            if (destroy) Destroy(item.GameObject().transform.parent.gameObject);
            cooktileOnHold = null;
            tileOverlay.SetActive(false);
            ResetTileSortOrder();
        }

        public void ResetCookTileOnHold()
        {
            cooktileOnHold = null;
        }

        public void Cook()
        {
            EnsureStateMachine().Cook();
        }

        public void ExecuteCook()
        {
            // if (cookType == CookType.None) return;

            Debug.Log("[CookManager] Cook Started!");
            var ingredients = (from cookTile in cookTiles where cookTile.item select cookTile.item).ToList();

            var cookFactory = new CookFactory(gradePolicy);

            var result = cookFactory.Make(ingredients.ToArray());
            if (result)
            {
                Debug.Log($"[CookManager] Will output {result.ItemName}");
                EnsureStateMachine().ExitCook(result);
                return;
            }

            Debug.Log("[CookManager] No available recipe for this set!");
        }

        private IEnumerator CookingCoroutine(Item cookItem)
        {
            yield return new WaitForSeconds(cookingTime);
            inventoryManager.AddItem(cookItem);
            Debug.Log("[CookManager] Cooking Complete!");
            //Add notifier here!
        }

        public void ExitCookBtn()
        {
            EnsureStateMachine().ExitCook(null);
        }

        public void ExecuteExitCook(Item cookItem)
        {
            inventoryManager.DisableDrag();

            Debug.Log("A");
            cookBtn.SlideOut(false, () =>
            {
                Debug.Log("B");
                cooks.GetComponent<ISlideOut>().SlideOut(false, () =>
                {
                    Debug.Log("C");
                    cooks.SetActive(false);

                    inventoryManager.CloseInventory(() => inventoryManager.ChangeToInventory());

                    if (cookItem)
                    {
                        Debug.Log("[CookManager] Cleaning Cook Elements");

                        menuBtnOnHold.StartCookingBar(cookingTime);
                        menuBtnOnHold = null;

                        StartCoroutine(CookingCoroutine(cookItem));

                        foreach (var cookTile in cookTiles)
                        {
                            cookTile.RemoveItemWithoutAdding();
                        }
                    }
                    else
                    {
                        foreach (var cookTile in cookTiles)
                        {
                            cookTile.RemoveItem();
                        }

                        menuBtnOnHold = null;
                    }

                    foreach (var btn in cookMenuBtns)
                    {
                        btn.gameObject.SetActive(true);
                        btn.GetComponent<BoxCollider2D>().enabled = true;
                        btn.SlideOut(true, () =>
                        {
                            Debug.Log("D");
                            if (!Mathf.Approximately(btn.GetComponent<SpriteRenderer>().color.a, 1))
                            {
                                btn.GetComponent<FadingController>().FadeIn();
                            }
                        });
                    }

                    background.FadeIn();

                    arrowController.MoveArrowsInToScreen();
                    backBtn.SlideOut(true, () =>
                    {
                        Debug.Log("E");
                        EnsureStateMachine().CompleteExit();
                    });
                });

                // cookType = CookType.None;
                // foreach (var cookTypeBtn in cookTypeBtns)
                // {
                //     cookTypeBtn.FadeOut(false);
                // }
            });
        }
    }
}