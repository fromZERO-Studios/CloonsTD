using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace CloonsTD {
    public class UIGoButton : MonoBehaviour {
        [SerializeField] private Button _goButton;

        private void Awake() {
            Assert.IsNotNull(_goButton, "_goButton is not assigned in the UIGoButton");
        }

        private void OnEnable() {
            _goButton.onClick.AddListener(HandleGoClicked);
            GameManager.OnRoundRunningChanged += HandleRoundRunningChanged;
        }

        private void OnDisable() {
            _goButton.onClick.RemoveListener(HandleGoClicked);
            GameManager.OnRoundRunningChanged -= HandleRoundRunningChanged;
        }

        private void HandleGoClicked() => GameManager.main.StartNextRound();

        private void HandleRoundRunningChanged(bool isRunning) => _goButton.interactable = !isRunning;
    }
}