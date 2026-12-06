using System;
using UnityEngine;

namespace ScaleAndSteel.Core
{
    public class PlayerProgression : MonoBehaviour
    {
        [Header("Leveling")]
        [SerializeField] private int startingXpToNext = 30;
        [SerializeField] private float xpScalingFactor = 1.35f;

        public int Level { get; private set; } = 1;
        public int CurrentXp { get; private set; }
        public int XpToNextLevel { get; private set; }

        public event Action<int, int, int> OnXpChanged; // currentXp, xpToNext, level
        public event Action<int> OnLevelUp;             // newLevel

        private void Awake()
        {
            XpToNextLevel = startingXpToNext;
        }

        public void AddXp(int amount)
        {
            if (amount <= 0) return;
            CurrentXp += amount;

            while (CurrentXp >= XpToNextLevel)
            {
                CurrentXp -= XpToNextLevel;
                Level++;
                XpToNextLevel = Mathf.RoundToInt(XpToNextLevel * xpScalingFactor);
                OnLevelUp?.Invoke(Level);
            }

            OnXpChanged?.Invoke(CurrentXp, XpToNextLevel, Level);
        }
    }
}