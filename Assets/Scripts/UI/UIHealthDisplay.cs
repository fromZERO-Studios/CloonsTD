using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

namespace CloonsTD {
    public class UIHealthDisplay : MonoBehaviour {
        [SerializeField] private TextMeshProUGUI _healthText;

        private void Awake() {
            Assert.IsNotNull(_healthText, "_healthText is not assigned in the UIHealthDisplay");
        }

        private void OnEnable() {
            GameManager.OnHPChanged += UpdateText;

            if (GameManager.main != null) {
                UpdateText(GameManager.main.HP);
            }
        }

        private void OnDisable() {
            GameManager.OnHPChanged -= UpdateText;
        }

        private void UpdateText(float hp) {
            _healthText.text = $"♥ {Mathf.CeilToInt(hp)}";
        }
    }
}