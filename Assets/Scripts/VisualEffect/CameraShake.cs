using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Shake Settings")]
    [Tooltip("How long the shaking will last")]
    [SerializeField] private float duration = 0.15f;

    [Tooltip("shaeke intensity")]
    [SerializeField] private float magnitude = 0.3f;

    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        originalPosition = transform.localPosition;
    }

    /// <summary>
    /// The main function that shakes the camera when damage is dealt.
    /// </summary>
    public void TriggerShake()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = originalPosition;
        }

        shakeCoroutine = StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
    }

    public void OnEnable()
    {
        EnemyHealth.OnEnemyDamage += TriggerShake;
    }
    public void OnDisable()
    {
        EnemyHealth.OnEnemyDamage -= TriggerShake;
    }
}