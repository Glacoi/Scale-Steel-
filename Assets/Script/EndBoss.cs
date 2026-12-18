using System;
using UnityEngine;

namespace ScaleAndSteel.Core
{
    public class EndBoss : MonoBehaviour
    {
        public event Action OnBossDefeated;

        [Header("Boss Contact & Aura Damage")]
        [SerializeField] private float bossDamage = 20f;
        [SerializeField] private float damageInterval = 0.75f;
        [SerializeField] private float auraRadius = 2.5f;
        [SerializeField] private bool useAuraPulse = true;

        private float _damageTimer;
        private bool _defeated;

        private void Update()
        {
            if (_defeated) return;

            if (_damageTimer > 0f)
                _damageTimer -= Time.deltaTime;

            if (useAuraPulse && _damageTimer <= 0f)
            {
                DamagePlayerInAura();
            }
        }

        private void DamagePlayerInAura()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null) return;

            PlayerHealth health = playerObj.GetComponentInParent<PlayerHealth>();
            if (health == null || health.IsDead) return;

            float dist = Vector2.Distance(transform.position, playerObj.transform.position);
            if (dist <= auraRadius)
            {
                IDamageable damageable = playerObj.GetComponent<IDamageable>()
                    ?? playerObj.GetComponentInParent<IDamageable>();

                if (damageable != null)
                {
                    damageable.TakeDamage(bossDamage);
                    _damageTimer = damageInterval;
                }
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryDealContactDamage(other.gameObject);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryDealContactDamage(collision.gameObject);
        }

        private void TryDealContactDamage(GameObject targetObj)
        {
            if (_defeated || _damageTimer > 0f) return;
            if (!targetObj.CompareTag("Player")) return;

            PlayerHealth health = targetObj.GetComponentInParent<PlayerHealth>();
            if (health != null && health.IsDead) return;

            IDamageable damageable = targetObj.GetComponent<IDamageable>()
                ?? targetObj.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(bossDamage);
                _damageTimer = damageInterval;
            }
        }

        private void OnDestroy()
        {
            if (_defeated) return;
            _defeated = true;
            if (!gameObject.scene.isLoaded) return;
            OnBossDefeated?.Invoke();
        }
    }
}