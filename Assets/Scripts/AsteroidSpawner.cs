using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] private Asteroid _asteroidPrefab;
    [SerializeField] private float _minSpawnRate = 1f;
    [SerializeField] private float _maxSpawnRate = 3f;
    [SerializeField] private ShipController _player;

    private Camera _camera;
    private float _elapsedTime;
    private float _spawnRate;

    private void Awake()
    {
        _camera = Camera.main;
    }
    private void Start()
    {
        _spawnRate = Random.Range(_minSpawnRate, _maxSpawnRate);
    }

    private void Update()
    {
        if (_elapsedTime < _spawnRate)
        {
            _elapsedTime += Time.deltaTime;
        }
        else
        {
            Spawn();
            _elapsedTime = 0;
            _spawnRate = Random.Range(_minSpawnRate, _maxSpawnRate);
        }
    }

    private void Spawn()
    {
        var maxBounds = _camera.ScreenToWorldPoint(new(Screen.width, Screen.height));
        var minBounds = _camera.ScreenToWorldPoint(Vector3.zero);
        var spawnPos = new Vector2(Random.Range(minBounds.x, maxBounds.x), Random.Range(minBounds.y, maxBounds.y));
        var asteroid = Instantiate(_asteroidPrefab, spawnPos, Quaternion.identity);
        asteroid.SetDirection((Vector2)_player.transform.position - spawnPos);
    }
}
