using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

namespace CloonsTD {
    public class UICashDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _cashText;


        private void Awake() {
            Assert.IsNotNull(_cashText, "_cashText is not assigned in the UICashDisplay");
        }


        private void OnEnable() {
            EconomyManager.OnCashChanged += UpdateText;

            if (EconomyManager.main != null) {
                UpdateText(EconomyManager.main.CurrentCash);
            }
        }

        private void OnDisable() {
            EconomyManager.OnCashChanged -= UpdateText;
        }

        private void UpdateText(int cash) {
            _cashText.text = $"$ {cash}";
        }
        
        [ContextMenu("Test +$50")]
        private void TestAdd() {
            EconomyManager.AddCash(50);
        }
    }    
}

