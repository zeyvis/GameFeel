using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] private MeleeWeapon _equippedWeapon;

    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private bool _isAttacking = false;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !_isAttacking)
        {
            StartAttack();
        }
    }

    private void StartAttack()
    {
        _isAttacking = true;
        _playerMovement.CanMove = false;
        _playerAnimator.SetTrigger(AttackHash);
    }

    // --- ANIMATION EVENTS ---

    /// <summary>
    /// Use it just as the sword begins to swing.
    /// </summary>
    public void OnAttackImpactStart()
    {
        _equippedWeapon.EnableWeapon();
    }

    /// <summary>
    /// Use it when the sword swing finishes.
    /// </summary>
    public void OnAttackImpactEnd()
    {
        _equippedWeapon.DisableWeapon();
    }


    /// <summary>
    /// Use at the end of the animation.
    /// </summary>
    public void OnAttackComplete()
    {
        _isAttacking = false;
        _playerMovement.CanMove = true;
        _equippedWeapon.DisableWeapon();
    }
}