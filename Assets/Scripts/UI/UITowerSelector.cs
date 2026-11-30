using System;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace CloonsTD {
    public class UITowerSelector : MonoBehaviour {
        [Serializable]
        public class TowerOption {
            public Button button;
            public TextMeshProUGUI label;
            public MonkeyHandler monkeyPrefab;
        }

        [SerializeField] private TowerOption[] _towers;

        private void Awake() {
            foreach (var tower in _towers) {
                Assert.IsNotNull(tower.button, "Button is not assigned in the UITowerSelector");
                Assert.IsNotNull(tower.monkeyPrefab, "Monkey prefab is not assigned in the UITowerSelector");

                var monkeyPrefab = tower.monkeyPrefab;
                tower.button.onClick.AddListener(() => MonkeyPlacer.main.BeginPlacing(monkeyPrefab));
            }
        }

        private void Start() {
            foreach (var tower in _towers) {
                if (tower.label != null) {
                    tower.label.text = $"{tower.monkeyPrefab.DisplayName}\n$ {tower.monkeyPrefab.Data.cost}";
                }
            }
        }

        private void OnEnable() {
            EconomyManager.OnCashChanged += RefreshAffordability;
        }

        private void OnDisable() {
            EconomyManager.OnCashChanged -= RefreshAffordability;
        }

        private void RefreshAffordability(int cash) {
            foreach (var tower in _towers) {
                tower.button.interactable = cash >= tower.monkeyPrefab.Data.cost;
            }
        }
    }
}
