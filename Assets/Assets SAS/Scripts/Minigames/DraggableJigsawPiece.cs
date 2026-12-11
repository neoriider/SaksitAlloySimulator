using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;

public class DraggableJigsawPiece : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform targetSlot;
    [SerializeField] private float snapDistance = 80f; // ปรับระยะดูดให้แปะง่ายขึ้น
    public bool isSnapped { get; private set; }
    public Action onSnapped;

    private RectTransform rectTransform;
    private Vector2 startPos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        isSnapped = false;
        rectTransform.anchoredPosition = startPos;
        GetComponent<Image>().color = Color.white;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isSnapped) return;
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isSnapped || targetSlot == null) return;

        if (Vector2.Distance(rectTransform.anchoredPosition, targetSlot.anchoredPosition) <= snapDistance)
        {
            rectTransform.anchoredPosition = targetSlot.anchoredPosition;
            isSnapped = true;
            GetComponent<Image>().color = Color.green;
            onSnapped?.Invoke();
        }
    }
}