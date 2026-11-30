using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

namespace CloonsTD {
    public class UILevelRoundDisplay : MonoBehaviour {
        private const int ROUNDS_PER_LEVEL = 5;

        [SerializeField] private SaveData _saveData;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _roundText;

        private void Awake() {
            Assert.IsNotNull(_saveData, "_saveData is not assigned in the UILevelRoundDisplay");
            Assert.IsNotNull(_levelText, "_levelText is not assigned in the UILevelRoundDisplay");
            Assert.IsNotNull(_roundText, "_roundText is not assigned in the UILevelRoundDisplay");
        }

        private void OnEnable() {
            _saveData.OnRoundStarted += UpdateRound;
            _saveData.OnRoundFinished += UpdateRound;
            _saveData.OnLevelStart += UpdateLevel;

            Refresh();
        }

        private void OnDisable() {
            _saveData.OnRoundStarted -= UpdateRound;
            _saveData.OnRoundFinished -= UpdateRound;
            _saveData.OnLevelStart -= UpdateLevel;
        }

        private void UpdateLevel(int level) {
            _levelText.text = $"Level: {level}";
        }

        private void UpdateRound(int roundIndex) {
            _roundText.text = $"Round: {roundIndex + 1}/{ROUNDS_PER_LEVEL}";
        }

        private void Refresh() {
            UpdateLevel(_saveData.currentData.level);
            UpdateRound(_saveData.currentData.round);
        }

        [ContextMenu("Test Update round")]
        private void TestNextRound() {
            _saveData.OnRoundStarted?.Invoke(_saveData.currentData.round + 1);
        }
    }
}
