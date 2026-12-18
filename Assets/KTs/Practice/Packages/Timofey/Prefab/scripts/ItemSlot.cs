using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [Header("Items_image")]
    [SerializeField] private Image[] items;

    [Header("Slot_objects")]
    [SerializeField] private GameObject[] slotObjects;

    [Header("Animation_stat")]
    [SerializeField] private float selectedScale = 1.5f;
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float lerpSpeed = 10f;

    private int selectedIndex = -1;

    void Start()
    {
        if (slotObjects != null)
        {
            for (int i = 0; i < slotObjects.Length; i++)
            {
                if (slotObjects[i] != null)
                {
                    slotObjects[i].SetActive(false);
                }
            }
        }
    }

    public void OnItem1Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(0);
    }

    public void OnItem2Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(1);
    }

    public void OnItem3Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(2);
    }

    public void OnItem4Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(3);
    }

    public void OnItem5Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(4);
    }

    private void SelectSlot(int index)
    {
        if (index < 0 || index >= items.Length) return;

        if (selectedIndex == index) return;

        selectedIndex = index;

        if (slotObjects != null)
        {
            for (int i = 0; i < slotObjects.Length; i++)
            {
                if (slotObjects[i] != null)
                {
                    slotObjects[i].SetActive(i == index);
                }
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null) continue;

            float targetScale = (i == selectedIndex) ? selectedScale : normalScale;
            Vector3 currentScale = items[i].rectTransform.localScale;

            Vector3 newScale = new Vector3(
                Mathf.Lerp(currentScale.x, targetScale, Time.deltaTime * lerpSpeed),
                Mathf.Lerp(currentScale.y, targetScale, Time.deltaTime * lerpSpeed),
                currentScale.z
            );

            items[i].rectTransform.localScale = newScale;
        }
    }
}