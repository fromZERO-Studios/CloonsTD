using UnityEngine;
using UnityEngine.SceneManagement;

namespace CloonsTD {
    public class StartFromMainMenu : MonoBehaviour
    {
        private void Start() {
            if (SaveSystem.Instance == null) {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }    
}

