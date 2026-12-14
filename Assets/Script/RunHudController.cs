using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScaleAndSteel.Core
{
    public class RunHudController : MonoBehaviour
    {
        [Header("HUD References")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Slider xpSlider;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text scoreGoldText;

        [Header("End Screen (Win / Lose)")]
        [SerializeField] private GameObject endPanelRoot;
        [SerializeField] private GameObject victoryObject;
        [SerializeField] private GameObject defeatObject;
        [SerializeField] private TMP_Text endSummaryText;
        [SerializeField] private Button restartButton;

        [Header("Tracked Systems (Optional Auto-Find)")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerProgression playerProgression;

        private void Awake()
        {
            if (playerHealth == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null)
                {
                    playerHealth = p.GetComponent<PlayerHealth>();
                    playerProgression = p.GetComponent<PlayerProgression>();
                }
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(HandleRestartClicked);
            }

            if (endPanelRoot != null)
            {
                endPanelRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += HandleHealthChanged;
                HandleHealthChanged(playerHealth.CurrentHp, playerHealth.MaxHp);
            }

            if (playerProgression != null)
            {
                playerProgression.OnXpChanged += HandleXpChanged;
                HandleXpChanged(playerProgression.CurrentXp, playerProgression.XpToNextLevel, playerProgression.Level);
            }

            SubscribeToGameManager();
        }

        private void Start()
        {
            SubscribeToGameManager();
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= HandleHealthChanged;

            if (playerProgression != null)
                playerProgression.OnXpChanged -= HandleXpChanged;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
                GameManager.Instance.OnScoreOrGoldChanged -= HandleScoreOrGoldChanged;
            }
        }

        private void SubscribeToGameManager()
        {
            if (GameManager.Instance == null) return;

            GameManager.Instance.OnStateChanged -= HandleStateChanged;
            GameManager.Instance.OnStateChanged += HandleStateChanged;

            GameManager.Instance.OnScoreOrGoldChanged -= HandleScoreOrGoldChanged;
            GameManager.Instance.OnScoreOrGoldChanged += HandleScoreOrGoldChanged;

            HandleScoreOrGoldChanged(GameManager.Instance.Score, GameManager.Instance.RunGold);
            HandleStateChanged(GameManager.Instance.CurrentState);
        }

        private void Update()
        {
            if (timerText != null && GameManager.Instance != null)
            {
                if (GameManager.Instance.CurrentState == RunState.BossFight)
                {
                    timerText.text = "DEFEAT THE BOSS!";
                }
                else
                {
                    float remaining = GameManager.Instance.RemainingTime;
                    int minutes = Mathf.FloorToInt(remaining / 60f);
                    int seconds = Mathf.FloorToInt(remaining % 60f);
                    timerText.text = $"{minutes:00}:{seconds:00}";
                }
            }
        }

        private void HandleHealthChanged(float currentHp, float maxHp)
        {
            if (hpSlider != null)
            {
                hpSlider.maxValue = maxHp;
                hpSlider.value = currentHp;
            }
        }

        private void HandleXpChanged(int currentXp, int xpToNext, int level)
        {
            if (xpSlider != null)
            {
                xpSlider.maxValue = Mathf.Max(1, xpToNext);
                xpSlider.value = currentXp;
            }

            if (levelText != null)
            {
                levelText.text = $"LV {level:00}";
            }
        }

        private void HandleScoreOrGoldChanged(int score, int gold)
        {
            if (scoreGoldText != null)
            {
                scoreGoldText.text = $"SCORE {score}  |  GOLD {gold}";
            }
        }

        private void HandleStateChanged(RunState state)
        {
            if (endPanelRoot == null) return;

            if (state == RunState.Victory)
            {
                endPanelRoot.SetActive(true);
                if (victoryObject != null) victoryObject.SetActive(true);
                if (defeatObject != null) defeatObject.SetActive(false);

                if (endSummaryText != null && GameManager.Instance != null)
                {
                    endSummaryText.text = $"You survived the run!\nScore: {GameManager.Instance.Score}  |  Gold: {GameManager.Instance.RunGold}";
                }
            }
            else if (state == RunState.Defeat)
            {
                endPanelRoot.SetActive(true);
                if (victoryObject != null) victoryObject.SetActive(false);
                if (defeatObject != null) defeatObject.SetActive(true);

                if (endSummaryText != null && GameManager.Instance != null)
                {
                    endSummaryText.text = $"The Knight fell in battle.\nScore: {GameManager.Instance.Score}  |  Gold: {GameManager.Instance.RunGold}";
                }
            }
            else if (state == RunState.Playing)
            {
                endPanelRoot.SetActive(false);
                if (victoryObject != null) victoryObject.SetActive(false);
                if (defeatObject != null) defeatObject.SetActive(false);
            }
        }

        private void HandleRestartClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartRun();
            }
        }
    }
}