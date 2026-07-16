using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public static event Action OnEnemyDamage;

    private IDamageFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponents<IDamageFeedback>();
    }

    public void TakeDamage()
    {
        OnEnemyDamage?.Invoke();

        foreach (var feedback in _feedbacks)
        {
            feedback.PlayFeedback();
        }
    }
}