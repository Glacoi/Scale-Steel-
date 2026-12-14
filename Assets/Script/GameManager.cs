using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScaleAndSteel.Core
{
    public enum RunState
    {
        Playing,
        PausedForUpgrade,
        BossFight,
        Victory,
        Defeat
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Run Rules")]
        [SerializeField] private float runDurationSeconds = 180f;
        [SerializeField] private PlayerHealth playerHealth;

        [Header("End Boss (Spawns at 00:00)")]
        [SerializeField] private EndBoss endBossPrefab;
        [SerializeField] private float bossSpawnDistance = 7f;

        public RunState CurrentState { get; private set; } = RunState.Playing;
        public float ElapsedTime { get; private set; }
        public float RemainingTime => Mathf.Max(0f, runDurationSeconds - ElapsedTime);
        public int Score { get; private set; }
        public int RunGold { get; private set; }
        public int BankedGold => PlayerPrefs.GetInt("ScaleAndSteel_BankedGold", 0);

        public event Action<RunState> OnStateChanged;
        public event Action<int, int> OnScoreOrGoldChanged;

        private EndBoss _activeBoss;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (playerHealth == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) playerHealth = p.GetComponent<PlayerHealth>();
            }
        }

        private void OnEnable()
        {
            if (playerHealth != null)
                playerHealth.OnPlayerDied += HandlePlayerDied;
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.OnPlayerDied -= HandlePlayerDied;

            if (_activeBoss != null)
                _activeBoss.OnBossDefeated -= HandleBossDefeated;
        }

        private void Update()
        {
            if (CurrentState != RunState.Playing) return;

            ElapsedTime += Time.deltaTime;
            if (ElapsedTime >= runDurationSeconds)
            {
                StartBossFight();
            }
        }

        private void StartBossFight()
        {
            if (endBossPrefab == null)
            {
                SetState(RunState.Victory);
                return;
            }

            Vector3 spawnCenter = playerHealth != null ? playerHealth.transform.position : Vector3.zero;
            Vector2 offset = UnityEngine.Random.insideUnitCircle.normalized * bossSpawnDistance;
            Vector3 spawnPos = spawnCenter + new Vector3(offset.x, offset.y, 0f);

            _activeBoss = Instantiate(endBossPrefab, spawnPos, Quaternion.identity);
            _activeBoss.OnBossDefeated += HandleBossDefeated;

            SetState(RunState.BossFight);
        }

        private void HandleBossDefeated()
        {
            if (CurrentState == RunState.Defeat) return;
            RegisterEnemyDefeated(1000, 50);
            SetState(RunState.Victory);
        }

        public void RegisterEnemyDefeated(int scorePoints = 100, int goldReward = 5)
        {
            Score += scorePoints;
            RunGold += goldReward;
            OnScoreOrGoldChanged?.Invoke(Score, RunGold);
        }

        public bool TrySpendGold(int amount)
        {
            if (amount <= 0 || RunGold < amount) return false;
            RunGold -= amount;
            OnScoreOrGoldChanged?.Invoke(Score, RunGold);
            return true;
        }

        public void SetUpgradePause(bool paused)
        {
            if (CurrentState == RunState.Victory || CurrentState == RunState.Defeat) return;
            Time.timeScale = paused ? 0f : 1f;
            SetState(paused
                ? RunState.PausedForUpgrade
                : (_activeBoss != null ? RunState.BossFight : RunState.Playing));
        }

        private void HandlePlayerDied()
        {
            SetState(RunState.Defeat);
        }

        private void SetState(RunState newState)
        {
            CurrentState = newState;
            if (newState == RunState.Victory || newState == RunState.Defeat)
            {
                int saved = BankedGold + RunGold;
                PlayerPrefs.SetInt("ScaleAndSteel_BankedGold", saved);
                PlayerPrefs.Save();
                Time.timeScale = 0f;
            }
            OnStateChanged?.Invoke(CurrentState);
        }

        public void RestartRun()
        {
            Time.timeScale = 1f;
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }
    }
}