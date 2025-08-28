using UnityEngine;

public class ScreenWrapBehaviour : MonoBehaviour
{
    private Camera _camera;
    private void Awake()
    {
        _camera = Camera.main;
    }
    private void Update()
    {
        // Converts the current position of the object
        // from world coordinates to a value between 0 and 1
        var viewportPosition = _camera.WorldToViewportPoint(transform.position);
        var newPosition = transform.position;

        // Check if the current position of the player exceeds
        // the left and right sides of the screen and invert the x-axis position
        if (viewportPosition.x > 1 || viewportPosition.x < 0)
        {
            newPosition.x = -newPosition.x;
        }

        // Do the same to the y-axis
        if (viewportPosition.y > 1 || viewportPosition.y < 0)
        {
            newPosition.y = -newPosition.y;
        }

        // Set the inverted positions to the current position of the player
        transform.position = newPosition;
    }
}
