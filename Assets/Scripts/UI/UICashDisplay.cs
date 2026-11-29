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
            
        }
    }    
}

