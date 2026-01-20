using UnityEngine;

namespace Entropy.Systems
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;       // Takip edilecek kiþi (Player)
        public float smoothSpeed = 5f; // Yumuþaklýk ayarý (Düþük = Daha akýcý)
        public Vector3 offset = new Vector3(0, 0, -10); // Mesafe (Z: -10 ÞART!)

        void LateUpdate()
        {
            if (target == null) return;

            // Hedef pozisyon (Karakterin yeri + Mesafe)
            Vector3 desiredPosition = target.position + offset;

            // Lerp fonksiyonu ile yumuþak geçiþ yap
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            transform.position = smoothedPosition;
        }
    }
}