
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TowerDragHandler : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Tower Settings")]
    [SerializeField] private GameObject towerPrefab;

    [Header("UI Settings")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform dragLayer;
    [SerializeField] private Image towerIcon;

    [Header("Build Detection")]
    [SerializeField] private LayerMask buildSpotLayer = ~0;

    private GameObject dragPreview;
    private RectTransform previewRect;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (towerIcon == null || dragLayer == null || canvas == null)
        {
            Debug.LogError("Brakuje referencji UI!");
            return;
        }

        if (towerPrefab == null)
        {
            Debug.LogError("Nie przypisano prefabu wieży!");
            return;
        }

        dragPreview = new GameObject("TowerDragPreview");
        dragPreview.transform.SetParent(dragLayer, false);
        dragPreview.transform.SetAsLastSibling();

        Image image = dragPreview.AddComponent<Image>();
        image.sprite = towerIcon.sprite;
        image.color = towerIcon.color;
        image.raycastTarget = false;

        previewRect = dragPreview.GetComponent<RectTransform>();
        previewRect.sizeDelta = new Vector2(70, 70);

        UpdatePreviewPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragPreview != null)
            UpdatePreviewPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragPreview == null)
            return;

        Camera gameCamera = Camera.main;

        if (gameCamera == null)
        {
            Debug.LogError("Nie znaleziono Main Camera!");
            Destroy(dragPreview);
            dragPreview = null;
            return;
        }

        Vector3 screenPosition = eventData.position;
        screenPosition.z = Mathf.Abs(gameCamera.transform.position.z);

        Vector3 worldPosition =
            gameCamera.ScreenToWorldPoint(screenPosition);

        Vector2 dropPosition = new Vector2(
            worldPosition.x,
            worldPosition.y
        );

        Collider2D hit = Physics2D.OverlapPoint(
            dropPosition,
            buildSpotLayer
        );

        bool placed = false;

        if (hit != null)
        {
            BuildSpot spot = hit.GetComponentInParent<BuildSpot>();

            if (spot != null && !spot.IsOccupied)
            {
                placed = spot.TryBuild(towerPrefab);
            }
        }

        if (placed)
            Debug.Log("WIEZA POSTAWIONA!");
        else
            Debug.Log("Nie mozna postawic wiezy w tym miejscu!");

        Destroy(dragPreview);
        dragPreview = null;
        previewRect = null;
    }

    private void UpdatePreviewPosition(PointerEventData eventData)
    {
        Camera eventCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : eventData.pressEventCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            dragLayer,
            eventData.position,
            eventCamera,
            out Vector2 localPosition))
        {
            previewRect.localPosition = localPosition;
        }
    }
}
