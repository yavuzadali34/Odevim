using Entropy.Systems;
using UnityEngine;

namespace Entropy.Player // Veya senin namespace'in neyse
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Ayarlar")]
        public float moveSpeed = 5f;

        private Rigidbody2D rb;
        private Animator anim;
        private Vector2 movement;

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponent<Animator>();
        }

        private void Update()
        {
            // Basit Adım Sesi Zamanlayıcısı
            float stepRate = 0.8f; // Yarım saniyede bir ses
            float nextStep = 0f;

            // 1. Girişleri Al (Klavye veya Joystick)
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");

            // 2. Animasyon Kontrolü
            if (movement != Vector2.zero) // Eğer hareket varsa
            {
                anim.SetBool("IsMoving", true);

                // Hangi yöne gidiyorsak Animator'a onu söyle
                anim.SetFloat("InputX", movement.x);
                anim.SetFloat("InputY", movement.y);
            }
            else
            {
                // Hareket yoksa Idle moduna geç
                // NOT: InputX ve InputY'yi SIFIRLAMIYORUZ! 
                // Böylece karakter son baktığı yönde durur.
                anim.SetBool("IsMoving", false);
            }

            // Hareket ediyor muyuz? (Yatay veya Dikey tuşlara basılıyor mu?)
            bool isMoving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
                            Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;

            // Hareket varsa ve zamanı geldiyse
            if (isMoving && Time.time > nextStep)
            {
                if (Entropy.Systems.AudioManager.Instance != null)
                {
                    Entropy.Systems.AudioManager.Instance.PlaySFX(Entropy.Systems.AudioManager.Instance.footStep);
                }

                nextStep = Time.time + stepRate;
            }

        }
        

        private void FixedUpdate()
        {
            float speedMod = 1f;

            // TileManager'a sor: Burası hızlı mı yavaş mı?
            if (Entropy.Systems.TileManager.Instance != null)
            {
                speedMod = Entropy.Systems.TileManager.Instance.GetSpeedModifier(transform.position);
            }

            // Hızı güncelle
            rb.MovePosition(rb.position + movement.normalized * (moveSpeed * speedMod) * Time.fixedDeltaTime);
        }
    }
}