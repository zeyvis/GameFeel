using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider _damageCollider;
    [SerializeField] private TrailRenderer _trailRenderer;

    private void Awake()
    {
        DisableWeapon();
    }

    /// <summary>
    /// It readies the weapon for firing by enabling its collider.
    /// </summary>
    public void EnableWeapon()
    {
        _damageCollider.enabled = true;
        if (_trailRenderer != null) _trailRenderer.emitting = true;
    }

    public void DisableWeapon()
    {
        _damageCollider.enabled = false;
        if (_trailRenderer != null) _trailRenderer.emitting = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage();
        }
    }
}