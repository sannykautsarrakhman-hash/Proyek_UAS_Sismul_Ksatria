using UnityEngine;

public class MusuhSentuh : MonoBehaviour
{
    // Fungsi ini aktif saat fisik slime menabrak fisik objek lain
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Mengecek apakah benda yang ditabrak memiliki Tag "Player" (Ksatria)
        if (collision.gameObject.CompareTag("Player"))
        {
            // Ambil script DarahPlayer dari ksatria
            DarahPlayer darah = collision.gameObject.GetComponent<DarahPlayer>();
            
            // Jika script darahnya ada, kurangi nyawanya!
            if (darah != null)
            {
                darah.KenaDamage(); // Memanggil fungsi kurang darah (hati)
                Debug.Log("Ksatria tertabrak Slime!");
            }
        }
    }
}