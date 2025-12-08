using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Enemy : MonoBehaviour
{
    private float _moveSpeed = 2f;
    private Rigidbody _rigidbody;

    public event Action<Enemy> GotOffScene;

    public Vector3 Direction { get; set; }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        MoveInDirection(Direction);
    }

    private void OnDisable()
    {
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
        Direction = Vector3.zero;
    }

    private void MoveInDirection(Vector3 direction)
    {
        transform.rotation = Quaternion.LookRotation(direction);
        transform.position += direction * _moveSpeed * Time.deltaTime;
    }
}
