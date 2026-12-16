using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class TowerShopButton : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TowerPlacer placer;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (placer != null) placer.BeginPlacement();
    }

    public void OnDrag(PointerEventData eventData) { }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (placer != null) placer.EndPlacement();
    }
    public TMP_Text priceText;

    void Start()
    {
    if (priceText != null && placer != null)
        priceText.text = placer.towerCost + "g";
    }
}