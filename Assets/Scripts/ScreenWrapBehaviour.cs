using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ScreenWrapBehaviour : MonoBehaviour
{
    private Camera _camera;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _camera = Camera.main;
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        var screenPosition = _camera.WorldToScreenPoint(transform.position);

        var rightSideOfScreenInWorld = _camera.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).x;
        var leftSideOfScreenInWorld = _camera.ScreenToWorldPoint(Vector2.zero).x;

        var topOfScreenInWorld = _camera.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height)).y;
        var bottomOfScreenInWorld = _camera.ScreenToWorldPoint(Vector2.zero).y;

        if (screenPosition.x <= 0 && _rigidbody.linearVelocity.x < 0)
        {
            transform.position = new(rightSideOfScreenInWorld, transform.position.y);
        }
        else if (screenPosition.x >= Screen.width && _rigidbody.linearVelocity.x > 0)
        {
            transform.position = new(leftSideOfScreenInWorld, transform.position.y);
        }
        else if (screenPosition.y >= Screen.height && _rigidbody.linearVelocity.y > 0)
        {
            transform.position = new(transform.position.x, bottomOfScreenInWorld);
        }
        else if (screenPosition.y <= 0 && _rigidbody.linearVelocity.y < 0)
        {
            transform.position = new(transform.position.x, topOfScreenInWorld);
        }
    }
}
