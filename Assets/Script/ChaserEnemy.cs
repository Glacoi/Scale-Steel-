using UnityEngine;

namespace ScaleAndSteel.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class ChaserEnemy : MonoBehaviour, IDamageable
    {
        [Header("Stats")]
        [SerializeField] private float moveSpeed = 2.6f;
        [SerializeField] private float maxHp = 30f;
        [SerializeField] private float contactDamage = 10f;

        [Header("Drops & Rewards")]
        [SerializeField] private XpGem xpGemPrefab;
        [SerializeField] private int scoreValue = 100;
        [SerializeField] private int goldValue = 5;

        private Rigidbody2D _rb;
        private Transform _player;
        private PlayerHealth _playerHealth;
        private float _currentHp;
        private bool _isDead;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _currentHp = maxHp;

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                _player = playerObj.transform;
                _playerHealth = playerObj.GetComponent<PlayerHealth>();
            }
        }

        private void FixedUpdate()
        {
            if (_isDead || _player == null)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            if (_playerHealth != null && _playerHealth.IsDead)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 direction = ((Vector2)_player.position - _rb.position).normalized;
            _rb.linearVelocity = direction * moveSpeed;
        }

        public void TakeDamage(float amount)
        {
            if (_isDead || amount <= 0f) return;

            _currentHp -= amount;
            if (_currentHp <= 0f)
            {
                _isDead = true;

                if (xpGemPrefab != null)
                {
                    Instantiate(xpGemPrefab, transform.position, Quaternion.identity);
                }

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegisterEnemyDefeated(scoreValue, goldValue);
                }

                Destroy(gameObject);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_isDead || !other.CompareTag("Player")) return;
            if (_playerHealth != null && _playerHealth.IsDead) return;

            if (other.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(contactDamage);
            }
        }
    }
}