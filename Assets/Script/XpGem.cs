using UnityEngine;

namespace ScaleAndSteel.Core
{
    [RequireComponent(typeof(Collider2D))]
    public class XpGem : MonoBehaviour
    {
        [SerializeField] private int xpValue = 10;
        [SerializeField] private float magnetRange = 2.5f;
        [SerializeField] private float pullSpeed = 7.5f;

        private Transform _player;
        private PlayerProgression _progression;

        private void Start()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                _player = p.transform;
                _progression = p.GetComponent<PlayerProgression>();
            }
        }

        private void Update()
        {
            if (_player == null) return;
            float dist = Vector2.Distance(transform.position, _player.position);
            if (dist <= magnetRange)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    _player.position,
                    pullSpeed * Time.deltaTime
                );
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && _progression != null)
            {
                _progression.AddXp(xpValue);
                Destroy(gameObject);
            }
        }
    }
}