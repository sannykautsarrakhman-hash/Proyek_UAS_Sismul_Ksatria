using UnityEngine;

public class MusuhPatroli : MonoBehaviour
{
    [Header("Pengaturan Patroli")]
    public float kecepatan = 2f;
    public bool hadapKanan = false; 
    public Transform deteksiTembok;
    public float jarakDeteksi = 0.5f;
    public LayerMask layerTanah;

    [Header("Pengaturan Serangan (Sihir)")]
    public Transform player; // Target ksatria
    public float jarakSerang = 5f; // Jarak sensor untuk mulai menembak
    public GameObject proyektilPrefab; // File peluru sihir
    public Transform titikTembak; // Ujung tongkat
    public float waktuAntarTembakan = 1.5f; // Jeda antar tembakan
    private float waktuTembakSelanjutnya;

    Rigidbody2D rb;
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Mengambil Animator dari UnitRoot musuh
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (player == null) return; // Mencegah error jika player kosong

        // Hitung jarak antara musuh dan ksatria
        float jarakKePlayer = Vector2.Distance(transform.position, player.position);

        if (jarakKePlayer <= jarakSerang)
        {
            // JIKA PLAYER DEKAT: Berhenti jalan dan bersiap menembak
            rb.velocity = new Vector2(0, rb.velocity.y);
            HadapKePlayer(); // Selalu melirik ke arah player

            // Timer menembak
            if (Time.time >= waktuTembakSelanjutnya)
            {
                TembakSihir();
                waktuTembakSelanjutnya = Time.time + waktuAntarTembakan;
            }
        }
        else
        {
            // JIKA PLAYER JAUH: Patroli bolak-balik seperti biasa
            Patroli();
        }
    }

    void Patroli()
    {
        if (hadapKanan)
            rb.velocity = new Vector2(kecepatan, rb.velocity.y);
        else
            rb.velocity = new Vector2(-kecepatan, rb.velocity.y);

        Vector2 arahMata = hadapKanan ? Vector2.right : Vector2.left;
        RaycastHit2D nabrakTembok = Physics2D.Raycast(deteksiTembok.position, arahMata, jarakDeteksi, layerTanah);

        if (nabrakTembok.collider != null)
        {
            BalikArah();
        }
    }

    void HadapKePlayer()
    {
        // Otomatis berbalik badan ke arah ksatria berada
        if (player.position.x > transform.position.x && !hadapKanan)
            BalikArah();
        else if (player.position.x < transform.position.x && hadapKanan)
            BalikArah();
    }

    void BalikArah()
    {
        hadapKanan = !hadapKanan;
        Vector3 skala = transform.localScale;
        skala.x *= -1;
        transform.localScale = skala;
    }

    void TembakSihir()
    {
        // Memicu animasi tebas/serang (jika aset SPUM musuh memilikinya)
        if (anim != null)
        {
            anim.SetTrigger("2_Attack");
        }

        // Memunculkan peluru sihir
        if (proyektilPrefab != null && titikTembak != null)
        {
            // Atur arah terbang sihir sesuai arah hadap musuh
            Quaternion rotasi = hadapKanan ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
            Instantiate(proyektilPrefab, titikTembak.position, rotasi);
        }
    }

    // Untuk melihat garis sensor dan lingkaran batas serangan di Unity Editor
    void OnDrawGizmosSelected()
    {
        if (deteksiTembok != null)
        {
            Gizmos.color = Color.red;
            Vector3 arahGaris = hadapKanan ? Vector3.right : Vector3.left;
            Gizmos.DrawRay(deteksiTembok.position, arahGaris * jarakDeteksi);
        }

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, jarakSerang);
    }
}