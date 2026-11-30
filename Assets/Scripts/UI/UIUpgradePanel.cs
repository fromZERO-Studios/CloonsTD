using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace CloonsTD {
    public class UIUpgradePanel : MonoBehaviour {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _towerNameText;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TextMeshProUGUI _upgradeButtonText;

        private MonkeyHandler _selectedMonkey;

        private void Awake() {
            Assert.IsNotNull(_panel, "_panel is not assigned in the UIUpgradePanel");
            Assert.IsNotNull(_towerNameText, "_towerNameText is not assigned in the UIUpgradePanel");
            Assert.IsNotNull(_upgradeButton, "_upgradeButton is not assigned in the UIUpgradePanel");
            Assert.IsNotNull(_upgradeButtonText, "_upgradeButtonText is not assigned in the UIUpgradePanel");

            _panel.SetActive(false);
        }

        private void OnEnable() {
            _upgradeButton.onClick.AddListener(HandleUpgradeClicked);
        }

        private void OnDisable() {
            _upgradeButton.onClick.RemoveListener(HandleUpgradeClicked);
        }

        public void Show(MonkeyHandler monkey) {
            _selectedMonkey = monkey;
            Refresh();
            _panel.SetActive(true);
        }

        public void Hide() {
            _selectedMonkey = null;
            _panel.SetActive(false);
        }

        private void Refresh() {
            _towerNameText.text = _selectedMonkey.DisplayName;

            var nextUpgrade = _selectedMonkey.NextUpgrade;
            _upgradeButton.interactable = nextUpgrade.HasValue;
            _upgradeButtonText.text = nextUpgrade.HasValue ? $"Upgrade ($ {nextUpgrade.Value.cost})" : "Max level";
        }

        private void HandleUpgradeClicked() {
            if (_selectedMonkey == null) return;

            var nextUpgrade = _selectedMonkey.NextUpgrade;
            if (!nextUpgrade.HasValue || !EconomyManager.SpendCash(nextUpgrade.Value.cost)) return;

            _selectedMonkey.Upgrade();
            Refresh();
        }

        [ContextMenu("Test Show")]
        private void TestShow() {
            var anyMonkey = FindAnyObjectByType<MonkeyHandler>();
            if (anyMonkey != null) Show(anyMonkey);
        }

        [ContextMenu("Test Hide")]
        private void TestHide() {
            Hide();
        }
    }
}

