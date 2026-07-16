using System.Collections;
using UnityEngine;

public class DamageKnockback : MonoBehaviour, IDamageFeedback
{
    [Header("Settings")]
    [Tooltip("The total distance the object will be pushed back when damage is received.")]
    [SerializeField] private float _knockbackDistance = 1.5f;

    [Tooltip("The duration in seconds it takes to complete the knockback movement.")]
    [SerializeField] private float _knockbackDuration = 0.2f;

    public void PlayFeedback() 
    {
        StopAllCoroutines();
        StartCoroutine(KnockbackRoutine());
    }

    private IEnumerator KnockbackRoutine()
    {
        float timer = 0f;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition - transform.forward * _knockbackDistance;

        while (timer < _knockbackDuration)
        {
            timer += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, targetPosition, timer / _knockbackDuration);
            yield return null;
        }
    }
}