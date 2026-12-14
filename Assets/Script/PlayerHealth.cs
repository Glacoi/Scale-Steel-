using System;
using UnityEngine;

namespace ScaleAndSteel.Core
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float invulnerabilityDuration = 0.6f;

        [Header("Optional Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private string hurtTrigger = "Hurt";
        [SerializeField] private string deathTrigger = "Death";

        public float CurrentHp { get; private set; }
        public float MaxHp => maxHp;
        public bool IsDead { get; private set; }

        public event Action<float, float> OnHealthChanged;
        public event Action OnPlayerDied;

        private float _invulnTimer;

        private void Awake()
        {
            CurrentHp = maxHp;
            if (animator == null) animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (_invulnTimer > 0f)
                _invulnTimer -= Time.deltaTime;
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || _invulnTimer > 0f || amount <= 0f) return;

            CurrentHp = Mathf.Max(0f, CurrentHp - amount);
            _invulnTimer = invulnerabilityDuration;
            OnHealthChanged?.Invoke(CurrentHp, maxHp);

            if (animator != null)
            {
                if (CurrentHp <= 0f)
                {
                    IsDead = true;
                    animator.SetTrigger(deathTrigger);
                    OnPlayerDied?.Invoke();
                }
                else
                {
                    animator.SetTrigger(hurtTrigger);
                }
            }
            else if (CurrentHp <= 0f)
            {
                IsDead = true;
                OnPlayerDied?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            CurrentHp = Mathf.Min(maxHp, CurrentHp + amount);
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }

        public void IncreaseMaxHp(float bonusHp, bool healBonus = true)
        {
            if (bonusHp <= 0f) return;
            maxHp += bonusHp;
            if (healBonus && !IsDead)
            {
                CurrentHp = Mathf.Min(maxHp, CurrentHp + bonusHp);
            }
            else
            {
                CurrentHp = Mathf.Min(maxHp, CurrentHp);
            }
            OnHealthChanged?.Invoke(CurrentHp, maxHp);
        }
    }
}