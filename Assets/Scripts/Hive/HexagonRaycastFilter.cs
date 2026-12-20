
using UnityEngine;
using UnityEngine.UI;

public class HexagonRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        RectTransform rect = (RectTransform)transform;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, screenPoint, eventCamera, out Vector2 point))
            return false;

        float x = Mathf.Abs(point.x);
        float y = Mathf.Abs(point.y);

        float halfWidth = rect.rect.width / 2f;
        float halfHeight = rect.rect.height / 2f;

        return y <= halfHeight &&
               x <= halfWidth &&
               y / halfHeight + x / halfWidth <= 1.5f;
    }
}
