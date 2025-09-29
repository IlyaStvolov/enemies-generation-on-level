using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class EnemiesSpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private int _poolCapacity;
    [SerializeField] private int _poolMaxSize;
    [SerializeField] private float _repeatRate;

    private SpawnPoint[] _spawnPoints;
    private ObjectPool<Enemy> _pool;

    public event Action<Vector3> CreatedMoveDirection;

    private void Awake()
    {
        _pool = new ObjectPool<Enemy>(
            createFunc: () => Instantiate(_enemyPrefab),
            actionOnGet: (enemy) => ActionOnGet(enemy),
            actionOnRelease: (enemy) => ActionOnRelease(enemy),
            actionOnDestroy: (enemy) => Destroy(enemy),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    private void Start()
    {
        _spawnPoints = FindObjectsOfType<SpawnPoint>();
        StartCoroutine(SpawnEnemyCountdown(_repeatRate));
    }

    private void ActionOnGet(Enemy enemy) 
    {
        enemy.GotOffScene += _pool.Release;

        enemy.transform.position = GetSpawnCoordinate();
        enemy.gameObject.SetActive(true);
        CreatedMoveDirection?.Invoke(CreateMoveDirection());
    }

    private void ActionOnRelease(Enemy enemy)
    {
        enemy.GotOffScene -= _pool.Release;

        enemy.gameObject.SetActive(false);
    }

    private IEnumerator SpawnEnemyCountdown(float repeatRate)
    {
        var wait = new WaitForSeconds(repeatRate);

        while (enabled)
        {
            _pool.Get();
            yield return wait;
        }
    }

    private Vector3 GetSpawnCoordinate()
    {
        int randomSpawnPointIndex = UnityEngine.Random.Range(0, _spawnPoints.Length);

        Vector3 spawnCoordinate = _spawnPoints[randomSpawnPointIndex].transform.position;

        return spawnCoordinate;
    }

    private Vector3 CreateMoveDirection()
    {
        Vector3 randomDirection = new Vector3(UnityEngine.Random.Range(-1f,1f), 0f, UnityEngine.Random.Range(-1f,1f)).normalized;

        return randomDirection;
    }
}
