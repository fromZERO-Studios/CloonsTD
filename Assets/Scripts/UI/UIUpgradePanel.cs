using System;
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
        
        // Alexandru suscríbete a este evento para hacer la Upgrade
        public event Action OnUpgradeClicked;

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

        public void Show(string towerName, int upgradeCost) {
            _towerNameText.text = towerName;
            _upgradeButtonText.text = $"Upgrade ($ {upgradeCost})";
            _panel.SetActive(true);
        }

        public void Hide() {
            _panel.SetActive(false);
        }

        private void HandleUpgradeClicked() {
            OnUpgradeClicked?.Invoke();
        }

        [ContextMenu("Test Show")]
        private void TestShow() {
            Show("Lanzadardos", 150);
        }

        [ContextMenu("Test Hide")]
        private void TestHide() {
            Hide();
        }
    }    
}

