using UnityEngine;
using UnityEngine.SceneManagement;

namespace CloonsTD {
    public class VictoryManager : MonoBehaviour
    {
        public void GoToMainMenu() {
            SceneManager.LoadScene("MainMenu");
        }

        public void ExitGame() {
            Debug.Log("Exit Game");
            Application.Quit();
        }
        
    }    
}

