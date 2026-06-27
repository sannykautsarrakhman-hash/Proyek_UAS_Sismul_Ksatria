using UnityEngine;

public class JebakanSpike : MonoBehaviour
{
    // Fungsi ini akan mendeteksi tabrakan fisik dengan spike
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Mengecek apakah yang menyentuh spike adalah karakter utama (Player)
        if (collision.gameObject.CompareTag("Player"))
        {
            // Mengambil kodingan DarahPlayer dari ksatria
            DarahPlayer darah = collision.gameObject.GetComponent<DarahPlayer>();
            
            if (darah != null)
            {
                darah.KenaDamage(); // Kurangi 1 hati
                Debug.Log("Aduh! Ksatria menginjak spike!");
            }
        }
    }
}