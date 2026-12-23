using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_InventorySlot : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler
{
    [SerializeField] private Image img_icon;
    [SerializeField] private TMP_Text txt_amount;
    [SerializeField] private Image img_highlightFrame;

    private InventoryView _view;
    public int GlobalSlotIndex { get; private set; }
    public IInventorySlot CurrentData { get; private set; }

    public void Setup(InventoryView view) // == Init
    {
        _view = view;
        img_highlightFrame.enabled = false;
    }

    public void Bind(int globalIndex, IInventorySlot data)
    {
        GlobalSlotIndex = globalIndex;
        CurrentData = data;

        if (data == null || data.IsEmpty)
        {
            img_icon.enabled = false;
            img_icon.sprite = null;
            txt_amount.text = string.Empty;
        }
        else
        {
            img_icon.enabled = true;
            img_icon.sprite = data.Item.Icon;
            txt_amount.text = data.Amount > 1 ? data.Amount.ToString() : string.Empty;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        img_highlightFrame.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        img_highlightFrame.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (CurrentData == null || CurrentData.IsEmpty) return;

        if (eventData.button == PointerEventData.InputButton.Right)
            _view.OnSlotRightClicked(GlobalSlotIndex);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (CurrentData == null || CurrentData.IsEmpty) return;

        _view.BeginDrag(this, eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _view.UpdateDrag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _view.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        _view.DropOnSlot(this);
    }
}
