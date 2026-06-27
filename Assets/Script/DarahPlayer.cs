using UnityEngine;
using UnityEngine.UI; // Wajib untuk mengakses UI

public class DarahPlayer : MonoBehaviour
{
    public int nyawa = 3;
    public GameObject[] gambarHati; // Tempat menyimpan 3 gambar hati UI

    public void KenaDamage()
    {
        nyawa--; // Kurangi nyawa sebanyak 1
       
    // ... (kode kurangi nyawa/hati yang sudah kamu buat sebelumnya) ...

    if (nyawa <= 0)
    {
        Debug.Log("Player Mati!");
        // Tambahkan baris ajaib ini:
        FindObjectOfType<GameManager>().MunculkanLayarGameOver(); 
    }
        
        // Memperbarui tampilan hati di layar
        for (int i = 0; i < gambarHati.Length; i++)
        {
            if (i < nyawa)
            {
                gambarHati[i].SetActive(true); // Hati tetap muncul
            }
            else
            {
                gambarHati[i].SetActive(false); // Hati hilang/gelap karena darah berkurang
            }
        }

        // Jika nyawa habis
        if (nyawa <= 0)
        {
            Mati();
        }
    }

    void Mati()
    {
        Debug.Log("Game Over! Ksatria Gugur.");
        // Membuat karakter menghilang dari layar
        gameObject.SetActive(false); 
    }
}