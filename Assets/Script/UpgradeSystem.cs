using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScaleAndSteel.Core
{
    public enum UpgradeType
    {
        WeaponDamage,
        FireRate,
        MoveSpeed,
        MaxHpAndHeal,
        GoldPouch
    }

    [Serializable]
    public struct UpgradeOption
    {
        public UpgradeType type;
        public string title;
        public string description;
    }

    public class UpgradeSystem : MonoBehaviour
    {
        [Header("Player Systems")]
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private KnightMotor knightMotor;
        [SerializeField] private AutoProjectileWeapon weapon;

        [Header("Level-Up UI")]
        [SerializeField] private GameObject upgradePanelRoot;
        [SerializeField] private Button[] optionButtons;      // Size 3
        [SerializeField] private TMP_Text[] optionTitleTexts; // Size 3
        [SerializeField] private TMP_Text[] optionDescTexts;  // Size 3

        [Header("Gold Reroll (Uses Run Gold)")]
        [SerializeField] private Button rerollButton;
        [SerializeField] private TMP_Text rerollButtonText;
        [SerializeField] private int rerollGoldCost = 15;

        private readonly List<UpgradeOption> _pool = new List<UpgradeOption>
        {
            new UpgradeOption { type = UpgradeType.WeaponDamage, title = "Tempered Blade", description = "+8 Projectile Damage" },
            new UpgradeOption { type = UpgradeType.FireRate, title = "Swift Strike", description = "+20% Attack Speed" },
            new UpgradeOption { type = UpgradeType.MoveSpeed, title = "Light Boots", description = "+0.8 Move Speed" },
            new UpgradeOption { type = UpgradeType.MaxHpAndHeal, title = "Iron Vitality", description = "+25 Max HP & Heal 25" },
            new UpgradeOption { type = UpgradeType.GoldPouch, title = "Mercenary Bounty", description = "+25 Run Gold Instantly" }
        };

        private readonly UpgradeOption[] _currentChoices = new UpgradeOption[3];

        private void Awake()
        {
            if (progression == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null)
                {
                    progression = p.GetComponent<PlayerProgression>();
                    if (playerHealth == null) playerHealth = p.GetComponent<PlayerHealth>();
                    if (knightMotor == null) knightMotor = p.GetComponent<KnightMotor>();
                    if (weapon == null) weapon = p.GetComponent<AutoProjectileWeapon>();
                }
            }

            for (int i = 0; i < optionButtons.Length; i++)
            {
                int index = i;
                optionButtons[i].onClick.AddListener(() => SelectUpgrade(index));
            }

            if (rerollButton != null)
            {
                rerollButton.onClick.AddListener(TryRerollWithGold);
            }

            if (upgradePanelRoot != null)
            {
                upgradePanelRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (progression != null)
                progression.OnLevelUp += HandleLevelUp;
        }

        private void OnDisable()
        {
            if (progression != null)
                progression.OnLevelUp -= HandleLevelUp;
        }

        private void HandleLevelUp(int newLevel)
        {
            if (upgradePanelRoot == null) return;

            RollChoices();
            upgradePanelRoot.SetActive(true);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetUpgradePause(true);
            }
        }

        private void RollChoices()
        {
            List<UpgradeOption> temp = new List<UpgradeOption>(_pool);
            for (int i = 0; i < _currentChoices.Length; i++)
            {
                int pick = UnityEngine.Random.Range(0, temp.Count);
                _currentChoices[i] = temp[pick];
                temp.RemoveAt(pick);

                if (i < optionTitleTexts.Length && optionTitleTexts[i] != null)
                    optionTitleTexts[i].text = _currentChoices[i].title;
                if (i < optionDescTexts.Length && optionDescTexts[i] != null)
                    optionDescTexts[i].text = _currentChoices[i].description;
            }

            RefreshRerollButton();
        }

        private void RefreshRerollButton()
        {
            if (rerollButton == null || GameManager.Instance == null) return;
            bool canAfford = GameManager.Instance.RunGold >= rerollGoldCost;
            rerollButton.interactable = canAfford;
            if (rerollButtonText != null)
                rerollButtonText.text = $"Reroll ({rerollGoldCost} Gold)";
        }

        private void TryRerollWithGold()
        {
            if (GameManager.Instance == null) return;
            if (!GameManager.Instance.TrySpendGold(rerollGoldCost)) return;

            RollChoices();
        }

        private void SelectUpgrade(int index)
        {
            if (index < 0 || index >= _currentChoices.Length) return;

            UpgradeOption chosen = _currentChoices[index];
            switch (chosen.type)
            {
                case UpgradeType.WeaponDamage:
                    if (weapon != null) weapon.AddDamage(8f);
                    break;
                case UpgradeType.FireRate:
                    if (weapon != null) weapon.MultiplyFireRate(1.2f);
                    break;
                case UpgradeType.MoveSpeed:
                    if (knightMotor != null) knightMotor.AddMoveSpeed(0.8f);
                    break;
                case UpgradeType.MaxHpAndHeal:
                    if (playerHealth != null) playerHealth.IncreaseMaxHp(25f, true);
                    break;
                case UpgradeType.GoldPouch:
                    if (GameManager.Instance != null) GameManager.Instance.RegisterEnemyDefeated(0, 25);
                    break;
            }

            if (upgradePanelRoot != null)
                upgradePanelRoot.SetActive(false);

            if (GameManager.Instance != null)
                GameManager.Instance.SetUpgradePause(false);
        }
    }
}