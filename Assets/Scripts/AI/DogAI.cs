using UnityEngine;
using Entropy.Systems; // TileManager ve AudioManager buradaysa

namespace Entropy.AI
{
    public class DogAI : MonoBehaviour
    {
        [Header("Hareket Ayarları")]
        public Transform targetPlayer;
        public float baseSpeed = 3f;
        public float stopDistance = 1.5f;

        [Header("Uyarı Sistemi")]
        public float barkCooldown = 8f;
        private float lastBarkTime;

        private Animator anim;
        private Rigidbody2D rb;

        private void Start()
        {
            anim = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();

            if (targetPlayer == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) targetPlayer = player.transform;
            }
        }

        private void FixedUpdate()
        {
            if (targetPlayer == null) return;

            // 1. Zemini Kontrol Et (Uyarı mekanizması burada)
            bool isIce = CheckIfIce();

            // 2. Hareket
            float distance = Vector2.Distance(transform.position, targetPlayer.position);
            if (distance > stopDistance)
            {
                MoveToPlayer(isIce);
            }
            else
            {
                StopDog();
            }
        }

        bool CheckIfIce()
        {
            if (TileManager.Instance != null)
            {
                // Senin sistemindeki fonksiyon adı GetTileType olduğu için bunu kullandık
                string tileType = TileManager.Instance.GetTileType(transform.position);

                if (tileType == "Ice")
                {
                    // Buzdaysak ve havlama zamanı geldiyse
                    if (Time.time > lastBarkTime + barkCooldown)
                    {
                        Debug.Log("<color=yellow>KÖPEK HAVLIYOR: Dikkat, buz!</color>");

                        // SES ÇALMA (AudioManager Varsa)
                        if (AudioManager.Instance != null && AudioManager.Instance.dogBark != null)
                        {
                            AudioManager.Instance.PlaySFX(AudioManager.Instance.dogBark);
                        }

                        lastBarkTime = Time.time;
                    }
                    return true; // Evet buzdayız
                }
            }
            return false;
        }

        void MoveToPlayer(bool isIce)
        {
            // Buzdaysa yavaşlasın
            float currentSpeed = isIce ? (baseSpeed * 0.5f) : baseSpeed;

            Vector2 direction = (targetPlayer.position - transform.position).normalized;
            Vector2 newPos = Vector2.MoveTowards(transform.position, targetPlayer.position, currentSpeed * Time.fixedDeltaTime);

            rb.MovePosition(newPos);

            if (anim != null)
            {
                anim.SetFloat("InputX", direction.x);
                anim.SetFloat("InputY", direction.y);
                anim.SetBool("IsMoving", true);
            }
        }

        void StopDog()
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetBool("IsMoving", false);
        }
    }
}