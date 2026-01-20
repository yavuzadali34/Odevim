using UnityEngine;
using UnityEngine.UI;
using Entropy.UI;
using Entropy.Environment; // GlobalWeather burada olduðu için bunu ekledik
using Entropy.Systems;     // TileManager için

namespace Entropy.Player
{
    public class PlayerStats : MonoBehaviour
    {
        private bool hypothermiaWarningSent = false;

        [Header("Ayarlar")]
        public float maxTemperature = 100f;
        public float currentTemperature;
        public float freezeSpeed = 2f;

        [Header("UI Baðlantýsý")]
        public Image temperatureBarFill;

        private void Start()
        {
            Time.timeScale = 1f;
            currentTemperature = maxTemperature;
        }

        private void Update()
        {
            float totalTempChange = 0f;

            // 1. ZEMÝN ETKÝSÝ (TileManager)
            if (TileManager.Instance != null)
            {
                totalTempChange += TileManager.Instance.GetTempModifier(transform.position);
            }

            // 2. HAVA VE RÜZGAR ETKÝSÝ (Hocanýn Ýstediði Matematik)
            float windDamage = 0f;

            // Eðer GlobalWeather scripti sahnede varsa
            if (GlobalWeather.Instance != null && TileManager.Instance != null)
            {
                string tileType = TileManager.Instance.GetTileType(transform.position);

                // Sadece "Dýþarýdaysak" (Indoor deðilse) rüzgar etkilesin
                if (tileType != "Indoor")
                {
                    // GlobalWeather'daki "windChill" deðerini çekiyoruz.
                    // Rüzgar þiddetine göre ekstra hasar (Mathf.Abs ile pozitife çeviriyoruz)
                    windDamage = Mathf.Abs(GlobalWeather.Instance.windChill);
                }
            }

            // 3. HESAPLAMA VE UYGULAMA
            if (totalTempChange > 0)
            {
                // Zemin sýcaksa (Ateþ yaný veya Ev) ýsýnýrýz
                IncreaseTemperature(totalTempChange * Time.deltaTime);
            }
            else
            {
                // Üþüyorsak Formül: (Baz Donma Hýzý + Zemin Soðukluðu + RÜZGAR ETKÝSÝ)
                float totalDamage = freezeSpeed + Mathf.Abs(totalTempChange) + windDamage;
                DecreaseTemperature(totalDamage * Time.deltaTime);
            }

            UpdateUI();
        }

        public void DecreaseTemperature(float amount)
        {
            currentTemperature -= amount;

            // Hipotermi Uyarýsý
            if (currentTemperature <= (maxTemperature * 0.3f) && !hypothermiaWarningSent)
            {
                Debug.Log("<color=cyan>HÝPOTERMÝ: Rüzgarýn etkisiyle çok hýzlý donuyorsun!</color>");
                hypothermiaWarningSent = true;
            }
            if (currentTemperature > (maxTemperature * 0.3f))
            {
                hypothermiaWarningSent = false;
            }

            if (currentTemperature <= 0)
            {
                currentTemperature = 0;
                Die();
            }
        }

        public void IncreaseTemperature(float amount)
        {
            currentTemperature += amount;
            if (currentTemperature > maxTemperature) currentTemperature = maxTemperature;
        }

        void UpdateUI()
        {
            if (temperatureBarFill != null)
            {
                temperatureBarFill.fillAmount = currentTemperature / maxTemperature;
            }
        }

        void Die()
        {
            // Eðer GameOverManager varsa çaðýr
            if (Entropy.UI.GameOverManager.Instance != null)
                Entropy.UI.GameOverManager.Instance.ShowGameOver();
            else
                Debug.Log("ÖLDÜN (GameOverManager sahnede yok)");
        }
    }
}