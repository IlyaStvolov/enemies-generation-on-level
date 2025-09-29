using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Enemy : MonoBehaviour
{
    private float _moveSpeed = 2f;
    private Rigidbody _rigidbody;
    private EnemiesSpawner _spawner;
    private Vector3 _direction;
    private bool _gotDirection = false;

    public event Action<Enemy> GotOffScene;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _spawner = FindObjectOfType<EnemiesSpawner>();
    }

    private void Update()
    {
        MoveInDirection(_direction);
    }

    private void OnEnable()
    {
        _spawner.CreatedMoveDirection += GetMoveDirection;
    }

    private void OnDisable()
    {
        _spawner.CreatedMoveDirection -= GetMoveDirection;
        ResetToDefault();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent<Scene>(out Scene component))
            GotOffScene?.Invoke(this);
    }

    private void ResetToDefault()
    {
        transform.rotation = Quaternion.identity;
        _rigidbody.velocity = Vector3.zero;
        _gotDirection = false;
    }

    private void MoveInDirection(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction);
        transform.position += direction * _moveSpeed * Time.deltaTime;
    }

    private void GetMoveDirection(Vector3 direction)
    {
        if (_gotDirection == false)
        {
            _direction = direction;
            _gotDirection = true;
        }
    }
}
