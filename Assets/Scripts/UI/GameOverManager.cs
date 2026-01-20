using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yüklemek için þart

namespace Entropy.UI
{
    public class GameOverManager : MonoBehaviour
    {
        public GameObject gameOverPanel; // Az önce yaptýðýmýz panel

        // Singleton (Tekil Eriþim) - PlayerStats buradan ulaþacak
        public static GameOverManager Instance;

        private void Awake()
        {
            Instance = this;
        }

        public void ShowGameOver()
        {
            // Paneli aç
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            // Oyunu durdur (Zamaný dondur)
            Time.timeScale = 0f;
        }

        // Bu fonksiyonu "Tekrar Dene" butonuna baðlayacaðýz
        public void RestartGame()
        {
            // Zamaný tekrar normal hýza getir (Yoksa oyun donuk baþlar!)
            Time.timeScale = 1f;

            // Þu anki sahneyi baþtan yükle
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
