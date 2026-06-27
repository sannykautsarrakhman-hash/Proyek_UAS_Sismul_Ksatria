using UnityEngine;

public class DarahMusuh : MonoBehaviour
{
    [Header("Pengaturan Nyawa Musuh")]
    public int nyawa = 2; // Mengatur agar musuh butuh 2 kali hit baru mati

    // Fungsi ini dipanggil oleh AreaSerang milik Player saat klik kiri
    public void Hancur()
    {
        nyawa--; // Kurangi nyawa musuh sebanyak 1 setiap kena tebas

        Debug.Log("Musuh terkena sabetan! Sisa nyawa musuh: " + nyawa);

        // Cek apakah nyawa musuh sudah habis
        if (nyawa <= 0)
        {
            Debug.Log("Musuh mati!");
            Destroy(gameObject); // Menghancurkan objek musuh dari game
        }
    }
}