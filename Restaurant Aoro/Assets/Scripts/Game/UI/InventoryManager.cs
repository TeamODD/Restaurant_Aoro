using System;
using Game.UI;
using Game.UI.InventoryState;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    public GameObject[] panelObjects; // Panel1, 2, 3 (GameObject)
    public ArrowController arrowController;
    public RectTransform rightArrow;
    public Transform IngredientPanel;
    public Transform FoodPanel;
    public Image IngredientImg;
    public Image FoodImg;
    public InventoryController controller;
    public Camera mainCamera;
    public InventoryUIController uiController;
    public SlidingController backBtn;

    public Vector2 offset = new Vector2(1065f, 0f); //10.65f, 0f
    public Vector2 offsetCenter = new Vector2(545f, 0f); //5.45f, 0f

    public InventoryPanelMode CurrentPanelMode { get; private set; } = InventoryPanelMode.Default;
    public bool IsInventoryOpen => controller != null && controller.IsInventoryOpen;
    public bool IsTransitioning => controller != null && controller.IsTransitioning;

    private Dictionary<string, int> itemCounts = new Dictionary<string, int>();

    public Dictionary<string, int> GetAllItemsAsDict()
    {
        return new Dictionary<string, int>(itemCounts);
    }

    public void LoadFromDict(Dictionary<string, int> saved)
    {
        itemCounts = saved != null
            ? new Dictionary<string, int>(saved)
            : new Dictionary<string, int>();

        uiController.RebuildFromSaved(itemCounts);
    }

    private void Awake()
    {
        if (!instance) instance = this;
    }

    void Start()
    {
        RectTransform[] panelRects = new RectTransform[panelObjects.Length];
        for (int i = 0; i < panelObjects.Length; i++)
            panelRects[i] = panelObjects[i].GetComponent<RectTransform>();

        controller.Initialize(panelRects, offset);
        controller.SetRightArrow(rightArrow);

        foreach (RectTransform rect in panelRects)
            rect.anchoredPosition = offset;
    }

    public void ShowPanel(int index)
    {
        for (int i = 0; i < panelObjects.Length; i++)
            panelObjects[i].SetActive(i == index);
    }

    public void OnClickFoodButton()
    {
        controller.SwapToFoodPanel(IngredientPanel, FoodPanel, IngredientImg, FoodImg);
    }

    public void OnClickIngredientButton()
    {
        controller.SwapToIngredientPanel(IngredientPanel, FoodPanel, IngredientImg, FoodImg);
    }

    public void AddItem(Item item)
    {
        if (item == null) return;

        string key = item.ItemID;
        if (itemCounts.ContainsKey(key)) itemCounts[key]++;
        else itemCounts[key] = 1;
        // 도감 매니저가 없는 씬(Restaurant 3 등)에서도 아이템을 받을 수 있어야 한다.
        if (ItemCodexManager.Instance != null) ItemCodexManager.Instance.Unlock(item.ItemID);

        uiController.AddItemToInventory(item, itemCounts[key]);
    }

    public void OnClickToggleInventoryPosition()
    {
        controller.ToggleInventory(offsetCenter, 0.2f);
    }

    public void OpenInventory(Action onComplete = null)
    {
        controller.OpenInventory(offsetCenter, 0.2f, onComplete);
    }

    public void OpenForCooking(Action onComplete = null)
    {
        ChangeToIngredientInventory();
        controller.OpenInventory(offsetCenter, 0.2f, onComplete);
    }

    public void CloseInventory(Action onComplete = null)
    {
        controller.CloseInventory(0.2f, onComplete);
    }

    public void OnClickCloseInventoryPosition()
    {
        CloseInventory();
    }

    public void ChangeToInventory()
    {
        SetPanelMode(InventoryPanelMode.Default);
    }

    public void ChangeToFoodInventory()
    {
        SetPanelMode(InventoryPanelMode.Food);
    }

    public void ChangeToIngredientInventory()
    {
        SetPanelMode(InventoryPanelMode.Ingredient);
    }

    private void SetPanelMode(InventoryPanelMode mode)
    {
        CurrentPanelMode = mode;

        panelObjects[0].SetActive(mode == InventoryPanelMode.Default);
        panelObjects[1].SetActive(mode == InventoryPanelMode.Ingredient);
        panelObjects[2].SetActive(mode == InventoryPanelMode.Food);
    }

    public void EnableDrag()
    {
        var foodPanel = uiController.foodPanelContent;
        var igPanel = uiController.ingredientPanelContent;
        var foodInven = panelObjects[1];
        var igInven = panelObjects[2];

        foreach (var panel in foodPanel.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = true;
        }

        foreach (var panel in igPanel.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = true;
        }

        foreach (var panel in foodInven.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = true;
        }

        foreach (var panel in igInven.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = true;
        }
    }

    public void DisableDrag()
    {
        var foodPanel = uiController.foodPanelContent;
        var igPanel = uiController.ingredientPanelContent;
        var foodInven = panelObjects[1];
        var igInven = panelObjects[2];

        foreach (var panel in foodPanel.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = false;
        }

        foreach (var panel in igPanel.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = false;
        }

        foreach (var panel in foodInven.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = false;
        }

        foreach (var panel in igInven.GetComponentsInChildren<DraggingController>())
        {
            panel.isDraggable = false;
        }
    }
    public bool ConsumeItem(Item item)
    {
        if (item == null)
            return false;

        string itemId = item.ItemID;

        if (!itemCounts.TryGetValue(itemId, out int currentCount))
            return false;

        if (currentCount <= 0)
            return false;

        currentCount--;

        if (currentCount <= 0)
            itemCounts.Remove(itemId);
        else
            itemCounts[itemId] = currentCount;

        uiController.UpdateItemQuantity(item, currentCount);

        return true;
    }

    public int GetItemCount(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
            return 0;

        return itemCounts.TryGetValue(itemId, out int count)
            ? count
            : 0;
    }
}