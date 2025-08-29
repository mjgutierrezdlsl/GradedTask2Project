using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Asteroid : MonoBehaviour
{
    [SerializeField] private float _startForce = 5f;
    [SerializeField] private ParticleSystem _hitEffect;
    Rigidbody2D _rigidbody;
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }
    public void SetDirection(Vector2 direction)
    {
        _rigidbody.AddForce(direction.normalized * _startForce, ForceMode2D.Impulse);
    }
    public void TakeDamage()
    {
        var vfx = Instantiate(_hitEffect, transform.position, Quaternion.identity);
        vfx.Play();
        Destroy(gameObject);
    }
}
