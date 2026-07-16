using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private float _rotationSpeed = 12f;

    [Header("Animation Settings")]
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] private string _walkAnimParameter;

    public bool CanMove { get; set; } = true;

    private void Update()
    {

        if (!CanMove)
        {
            _playerAnimator.SetBool(_walkAnimParameter, false);
            return;
        }

        MoveAndRotate();
    }

    private void MoveAndRotate()
    {

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);

            transform.position += direction * _moveSpeed * Time.deltaTime;
            _playerAnimator.SetBool(_walkAnimParameter, true);
        }
        else
        {
            _playerAnimator.SetBool(_walkAnimParameter, false);
        }
    }
}