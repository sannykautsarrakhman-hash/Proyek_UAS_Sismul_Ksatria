using UnityEngine;

public class HitboxPlayer : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Laporan ke Console setiap kali pedang menyentuh sesuatu
        Debug.Log("Pedang menyentuh objek: " + collision.gameObject.name);

        // 2. Cari script DarahMusuh di objek yang tertabrak
        DarahMusuh musuh = collision.GetComponent<DarahMusuh>();
        
        // 3. Jika tidak ketemu, cari di objek Induknya (berjaga-jaga kalau salah kamar)
        if (musuh == null)
        {
            musuh = collision.GetComponentInParent<DarahMusuh>();
        }

        // 4. Jika akhirnya ketemu, kurangi nyawanya!
        if (musuh != null)
        {
            musuh.Hancur();
        }
    }
}