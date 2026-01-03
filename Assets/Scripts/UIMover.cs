using UnityEngine;
using UnityEngine.EventSystems;

public class UIMover : MonoBehaviour, IDragHandler
{
    private bool isActive = true;
    [SerializeField] GameObject UIMoveArea;
    [SerializeField] Canvas canvas;
    private RectTransform rectTransform;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void IDragHandler.OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        ClampInBounds();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Vector3 pos = rectTransform.anchoredPosition;
            isActive = !isActive;

            Vector3 posActive = new Vector3(pos.x, pos.y + 10000, pos.z);
            Vector3 posInactive = new Vector3(pos.x, pos.y - 10000, pos.z);

            rectTransform.anchoredPosition = isActive ? posActive : posInactive;
        }
    }

    private void ClampInBounds()
    {
        Vector2 pos = rectTransform.anchoredPosition;
        float halfWidth = rectTransform.rect.width / 2f;
        float halfHeight = rectTransform.rect.height / 2f;

        float clampedX = Mathf.Clamp(pos.x , - Screen.width / 2f + halfWidth, Screen.width / 2f - halfWidth);
        float clampedY = Mathf.Clamp(pos.y , - Screen.height / 2f + halfHeight, Screen.height / 2f - halfHeight);

        rectTransform.anchoredPosition = new Vector2(clampedX, clampedY);
    }
}
