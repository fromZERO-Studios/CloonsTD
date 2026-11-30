using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace CloonsTD {
    public class UIMainMenu : MonoBehaviour {
        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private SaveData _saveData;

        private void Start() {
            GameSettings.Apply(_audioMixer);
        }

        public void PlayGame() {
            _saveData.ResetData();

            _saveData.OnLevelStart?.Invoke(1);

            SceneManager.LoadScene("Level1");
        }

        public void LoadGame() {
            var saveSystem = SaveSystem.Instance;

            if (saveSystem == null) {
                Debug.LogError("There is not SaveSystem in the scene.");
                return;
            }

            if (!saveSystem.LoadGame()) {
                Debug.Log("No save found.");
                return;
            }

            _saveData.currentData.round = 0; // continuing restarts the saved level from its first round

            SceneManager.LoadScene($"Level{_saveData.currentData.level}");
        }

        public void OpenOptions() {
            UIOptions.Open();
        }

        public void QuitGame() {
            Debug.Log("Exit Game");
            Application.Quit();
        }

        // TODO: AudioMixer
    }
}