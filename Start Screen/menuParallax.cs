using UnityEngine;

public class MenuParallax : MonoBehaviour
{
    [Header("Parallax Settings")]
    public float offsetMultiplier = 50f;
    public float smoothTime = 0.3f;

    private Vector3 startPosition;
    private Vector3 velocity;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (Camera.main == null) return;

        // Read mouse position using old Input system
        Vector3 mousePos = Input.mousePosition;
        Vector3 viewportPos = Camera.main.ScreenToViewportPoint(mousePos);

        Vector2 offset = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f);

        Vector3 targetPosition = startPosition + new Vector3(offset.x * offsetMultiplier, offset.y * offsetMultiplier, 0f);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}
