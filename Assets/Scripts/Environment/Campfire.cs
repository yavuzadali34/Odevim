using UnityEngine;
using Entropy.Systems; // TileManager ve HeatSource için
using Entropy.Player;  // Envanter için

namespace Entropy.Environment
{
    public class Campfire : MonoBehaviour
    {
        [Header("Durum")]
        public bool isLit = false;
        public float burnDuration = 20f;
        private float timer;

        [Header("Bileþenler")]
        private Animator anim;        // Ateþ Animasyonu için
        private HeatSource heatSource; // Isýtma sistemi

        void Start()
        {
            anim = GetComponent<Animator>();
            heatSource = GetComponent<HeatSource>();

            // Baþlangýçta sönük olsun
            if (heatSource != null) heatSource.enabled = false;

            // Eðer animasyon varsa 'IsLit' parametresini false yap
            if (anim != null) anim.SetBool("IsLit", false);
        }

        void Update()
        {
            if (isLit)
            {
                timer -= Time.deltaTime;
                if (timer <= 0) Extinguish();
            }

            // 'E' tuþuna basýnca yakmayý dene
            if (Input.GetKeyDown(KeyCode.E) && IsPlayerClose())
            {
                TryToLightFire();
            }
        }

        bool IsPlayerClose()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return false;
            return Vector2.Distance(transform.position, player.transform.position) < 2.0f;
        }

        void TryToLightFire()
        {
            if (isLit) return;

            // 1. ZEMÝN KONTROLÜ
            if (TileManager.Instance != null)
            {
                string tile = TileManager.Instance.GetTileType(transform.position);
                if (tile == "Ice" || tile == "Water")
                {
                    Debug.Log("Zemin ýslak! Ateþ yanmýyor.");
                    return;
                }
            }

            // 2. KÝBRÝT KONTROLÜ
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();

            if (inventory != null && inventory.matchCount > 0)
            {
                inventory.matchCount--;
                LightFire();
                Debug.Log($"Ateþ Yakýldý! Kalan Kibrit: {inventory.matchCount}");
            }
            else
            {
                Debug.Log("Kibritin Yok! (Önce 'C' ile üret)");
            }
        }

        void LightFire()
        {
            isLit = true;
            timer = burnDuration;

            // SES EKLE:
            if (AudioManager.Instance != null && AudioManager.Instance.fireCrackling != null)
            {
                // Ateþin kendi üstüne bir AudioSource ekleyip onu çaldýrmak daha gerçekçi olur
                // Ama þimdilik basitçe genel sesi çalalým veya Loop yapalým
                AudioManager.Instance.PlaySFX(AudioManager.Instance.fireCrackling);
            }

            // Isýtmayý aç
            if (heatSource != null) heatSource.enabled = true;

            // Animasyonu baþlat (Yanma animasyonuna geç)
            if (anim != null) anim.SetBool("IsLit", true);

        }

        void Extinguish()
        {
            isLit = false;

            // Isýtmayý kapat
            if (heatSource != null) heatSource.enabled = false;

            // Animasyonu durdur (Sönmüþ haline geç)
            if (anim != null) anim.SetBool("IsLit", false);

            Debug.Log("Ateþ söndü.");
        }
    }
}