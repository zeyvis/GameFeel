using System.Collections;
using UnityEngine;

public class DamageFlash : MonoBehaviour, IDamageFeedback
{
    [Header("Settings")]
    [Tooltip("The Renderer component of the object to apply the flash effect to.")]
    [SerializeField] private Renderer _enemyMaterialRenderer;

    [Tooltip("How long the flash effect stays active in seconds before returning to the original color.")]
    [SerializeField] private float _flashDuration = 0.15f;

    private Color _originalColor;

    private void Start()
    {
        if (_enemyMaterialRenderer != null)
            _originalColor = _enemyMaterialRenderer.material.color;
    }

    public void PlayFeedback() 
    {
        StopAllCoroutines(); 
        StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        _enemyMaterialRenderer.material.color = Color.red;
        yield return new WaitForSeconds(_flashDuration);
        _enemyMaterialRenderer.material.color = _originalColor;
    }
}