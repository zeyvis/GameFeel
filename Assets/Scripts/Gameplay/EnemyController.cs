using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("References and Settings")]
    [SerializeField] private Transform _player;
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _rotateSpeed = 5f;
    [SerializeField] private float _stopDistance = 1f;


    private void Update()
    {
        if (_player == null) return;

        Vector3 direction = _player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotateSpeed * Time.deltaTime);
        }

        if (direction.sqrMagnitude > _stopDistance * _stopDistance)
        {
            transform.Translate(Vector3.forward * _moveSpeed * Time.deltaTime);
        }
    }
}