using UnityEngine;

namespace ScaleAndSteel.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 11f;
        [SerializeField] private float damage = 15f;
        [SerializeField] private float maxRange = 7.5f;

        private Rigidbody2D _rb;
        private Vector2 _direction;
        private Vector2 _startPosition;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void SetDamage(float newDamage)
        {
            damage = Mathf.Max(0f, newDamage);
        }

        public void Initialize(Vector2 direction)
        {
            _direction = direction.normalized;
            _startPosition = _rb.position;
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        private void FixedUpdate()
        {
            Vector2 nextPos = _rb.position + _direction * (speed * Time.fixedDeltaTime);
            _rb.MovePosition(nextPos);

            if (Vector2.Distance(_startPosition, nextPos) >= maxRange)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) return;

            if (other.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}