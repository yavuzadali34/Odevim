using UnityEngine;

namespace Entropy.Environment
{
    public class GlobalWeather : MonoBehaviour
    {
        public static GlobalWeather Instance;

        [Header("Hava Durumu")]
        public float globalTemperature = -10f; // Baþlangýç sýcaklýðý
        public float windChill = 0f;          // Rüzgar etkisi
        public float temperatureDropRate = 0.5f; // Dakikada kaç derece düþsün?

        [Header("Rüzgar")]
        public Vector2 windDirection = new Vector2(-1, 0); // Rüzgar sola esiyor
        public float windStrength = 5f; // Fiziksel itme gücü (Player'ý zorlasýn)

        void Awake()
        {
            Instance = this;
        }

        void Update()
        {
            // Zamanla hava soðusun (Akþam oluyor)
            globalTemperature -= temperatureDropRate * Time.deltaTime;

            // Rüzgar etkisi zamanla deðiþebilir (Sinüs dalgasý ile inip çýksýn)
            windChill = Mathf.Sin(Time.time * 0.1f) * 5f;
        }

        // PlayerStats bu fonksiyonu çaðýrýp "Hava kaç derece?" diye soracak
        public float GetCurrentTemp()
        {
            return globalTemperature - Mathf.Abs(windChill);
        }
    }
}