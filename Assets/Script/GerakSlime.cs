using UnityEngine;

public class GerakSlime : MonoBehaviour
{
    [Header("Pengaturan Lompatan")]
    public float kekuatanLompatTinggi = 5f; // Dorongan ke atas
    public float kekuatanLompatSamping = 3f; // Dorongan ke arah pemain
    public float jedaLompat = 2f; // Slime melompat setiap 2 detik

    private float waktuSekarang;
    private Rigidbody2D rb;
    private Transform pemain;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        waktuSekarang = jedaLompat; // Mulai hitung mundur

        // Otomatis mencari Ksatria menggunakan Tag "Player" yang sudah kamu pasang
        GameObject objPemain = GameObject.FindGameObjectWithTag("Player");
        if(objPemain != null)
        {
            pemain = objPemain.transform;
        }
    }

    void Update()
    {
        // Jika ksatrianya tidak ketemu atau sudah mati, slime diam saja
        if (pemain == null) return; 

        // Menghitung mundur waktu
        waktuSekarang -= Time.deltaTime;

        // Jika waktu tunggu sudah habis (menyentuh angka 0)
        if (waktuSekarang <= 0)
        {
            LompatKePemain();
            waktuSekarang = jedaLompat; // Ulangi timer kembali ke 2 detik
        }
    }

    void LompatKePemain()
    {
        // 1. Cek apakah ksatria ada di sebelah kiri atau kanan Slime
        float arahX = 1f; // Default ke kanan

        if (pemain.position.x < transform.position.x)
        {
            arahX = -1f; // Jika ksatria di kiri, ubah arah lompatan ke kiri
            
            // (Opsional) Membalikkan gambar slime agar menghadap kiri
            transform.localScale = new Vector3(-1, 1, 1); 
        }
        else
        {
            // Menghadap kanan
            transform.localScale = new Vector3(1, 1, 1);
        }

        // 2. Hapus sisa kecepatan sebelumnya agar lompatan stabil
        rb.velocity = Vector2.zero;

        // 3. Berikan gaya dorong (lompatan) ke atas dan ke arah X (kiri/kanan)
        Vector2 gayaLompat = new Vector2(arahX * kekuatanLompatSamping, kekuatanLompatTinggi);
        rb.AddForce(gayaLompat, ForceMode2D.Impulse);
    }
}