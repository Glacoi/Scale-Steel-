using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScaleAndSteel.Core
{
    public enum RunState
    {
        Playing,
        PausedForUpgrade,
        Victory,
        Defeat
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Run Rules")]
        [SerializeField] private float runDurationSeconds = 180f; // 3-minute win condition
        [SerializeField] private PlayerHealth playerHealth;

        public RunState CurrentState { get; private set; } = RunState.Playing;
        public float ElapsedTime { get; private set; }
        public float RemainingTime => Mathf.Max(0f, runDurationSeconds - ElapsedTime);
        public int Score { get; private set; }
        public int RunGold { get; private set; }

        public event Action<RunState> OnStateChanged;
        public event Action<int, int> OnScoreOrGoldChanged;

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
        }

        private void Update()
        {
            if (CurrentState != RunState.Playing) return;

            ElapsedTime += Time.deltaTime;
            if (ElapsedTime >= runDurationSeconds)
            {
                SetState(RunState.Victory);
            }
        }

        public void RegisterEnemyDefeated(int scorePoints = 100, int goldReward = 5)
        {
            Score += scorePoints;
            RunGold += goldReward;
            OnScoreOrGoldChanged?.Invoke(Score, RunGold);
        }

        public void SetUpgradePause(bool paused)
        {
            if (CurrentState == RunState.Victory || CurrentState == RunState.Defeat) return;
            Time.timeScale = paused ? 0f : 1f;
            SetState(paused ? RunState.PausedForUpgrade : RunState.Playing);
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