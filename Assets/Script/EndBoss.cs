using System;
using UnityEngine;

namespace ScaleAndSteel.Core
{
    public class EndBoss : MonoBehaviour
    {
        public event Action OnBossDefeated;

        private void OnDestroy()
        {
            if (!gameObject.scene.isLoaded) return;
            OnBossDefeated?.Invoke();
        }
    }
}