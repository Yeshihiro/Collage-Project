using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryView : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField] private UI_InventorySlot _slotPrefab;
    [SerializeField] private RectTransform _slotsContainer;
    private IInventory _inventory;

    [Header("AutoGrid")]
    [SerializeField] private float _targetSlotSize = 150f;
    [SerializeField] private GridLayoutGroup _gridLayout;
    private int _slotsPerPage = 12;

    [Header("Page")]
    [SerializeField] private Button button_prevPage;
    [SerializeField] private Button button_nextPage;
    [SerializeField] private TMP_Text txt_pageCounter;
    private int _currentPage;
    private readonly List<UI_InventorySlot> _uiSlots = new();

    [Header("Drag & Drop")]
    [SerializeField] private Image _dragGhostIcon;
    private UI_InventorySlot _draggedFromSlot;

    public int TotalPages => _inventory == null
        ? 1
        : Mathf.Max(1, Mathf.CeilToInt((float)_inventory.Capacity / _slotsPerPage));

    public void Initialize(IInventory inventory)
    {
        if (_inventory != null)
            _inventory.OnChanged -= Refresh;

        _inventory = inventory;
        _inventory.OnChanged += Refresh;

        // UPDATE ALL CANVASES
        Canvas.ForceUpdateCanvases();
        ConfigureGridAndCalculateSlots();

        BuildSlotPool();
        SetupButtons();
        SetPage(0);

        _dragGhostIcon.raycastTarget = false;
        _dragGhostIcon.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _inventory.OnChanged -= Refresh;
    }

    private void ConfigureGridAndCalculateSlots()
    {
        float availableWidth = _slotsContainer.rect.width - _gridLayout.padding.left - _gridLayout.padding.right;
        float availableHeight = _slotsContainer.rect.height - _gridLayout.padding.top - _gridLayout.padding.bottom;

        float spacingX = _gridLayout.spacing.x;
        float spacingY = _gridLayout.spacing.y;

        int columns = Mathf.Max(1, Mathf.FloorToInt((availableWidth + spacingX) / (_targetSlotSize + spacingX)));
        int rows = Mathf.Max(1, Mathf.FloorToInt((availableHeight + spacingY) / (_targetSlotSize + spacingY)));

        float cellWidth = (availableWidth - spacingX * (columns - 1)) / columns;
        float cellHeight = (availableHeight - spacingY * (rows - 1)) / rows;
        float finalSlotSize = Mathf.Max(10f, Mathf.Min(cellWidth, cellHeight));

        _gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridLayout.constraintCount = columns;
        _gridLayout.cellSize = new Vector2(finalSlotSize, finalSlotSize);

        _slotsPerPage = columns * rows;
    }

    private void BuildSlotPool()
    {
        foreach (var slot in _uiSlots)
            Destroy(slot.gameObject);

        _uiSlots.Clear();

        for (int i = 0; i < _slotsPerPage; i++)
        {
            var uiSlot = Instantiate(_slotPrefab, _slotsContainer);
            uiSlot.Setup(this);
            _uiSlots.Add(uiSlot);
        }
    }

    private void SetupButtons()
    {
        button_prevPage.onClick.RemoveAllListeners();
        button_nextPage.onClick.RemoveAllListeners();

        button_prevPage.onClick.AddListener(() => SetPage(_currentPage - 1));
        button_nextPage.onClick.AddListener(() => SetPage(_currentPage + 1));
    }

    public void SetPage(int pageIndex)
    {
        _currentPage = Mathf.Clamp(pageIndex, 0, TotalPages - 1);
        Refresh();
    }

    public void Refresh()
    {
        int startIndex = _currentPage * _slotsPerPage;

        for (int i = 0; i < _uiSlots.Count; i++)
        {
            int globalIndex = startIndex + i;
            if (globalIndex < _inventory.Capacity)
            {
                _uiSlots[i].gameObject.SetActive(true);
                _uiSlots[i].Bind(globalIndex, _inventory.Slots[globalIndex]);
            }
            else
            {
                _uiSlots[i].gameObject.SetActive(false);
            }
        }

        button_prevPage.interactable = _currentPage > 0;
        button_nextPage.interactable = _currentPage < TotalPages - 1;

        txt_pageCounter.text = $"{_currentPage + 1} / {TotalPages}";

        //Debug.Log($"Capacity: {_inventory.Capacity}, SlotsPerPage: {_slotsPerPage}, TotalPages: {TotalPages}");
    }

    // UI_InventorySlot events
    public void OnSlotRightClicked(int globalSlotIndex) // item use or description => for u
    {
        Debug.Log("Your realisation");
        //_inventory.TryRemoveAt(globalSlotIndex, 1);
    }

    public void BeginDrag(UI_InventorySlot fromSlot, Vector2 pointerPos)
    {
        _draggedFromSlot = fromSlot;
        _dragGhostIcon.sprite = fromSlot.CurrentData.Item.Icon;
        _dragGhostIcon.transform.position = pointerPos;
        _dragGhostIcon.gameObject.SetActive(true);
    }

    public void UpdateDrag(Vector2 pointerPos)
    {
        _dragGhostIcon.transform.position = pointerPos;
    }

    public void DropOnSlot(UI_InventorySlot targetSlot)
    {
        if (_draggedFromSlot == null || targetSlot == null) return;

        _inventory.TryMoveOrSwap(_draggedFromSlot.GlobalSlotIndex, targetSlot.GlobalSlotIndex);
    }

    public void EndDrag()
    {
        _draggedFromSlot = null;
        _dragGhostIcon.gameObject.SetActive(false);
    }
}
