using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gerak : MonoBehaviour
{
    [Header("Pengaturan Pergerakan")]
    public int speed = 5;
    public int kecepatanlompat = 8; 
    Rigidbody2D rb;
    public bool balik = true; 
    public int pindah; 
    public bool tanah;
    public LayerMask targetlayer;
    public Transform deteksitanah;
    public float jangkauan = 0.3f;

    [Header("Pengaturan Serangan")]
    Animator anim;
    public GameObject areaSerang; // Seret objek AreaSerang ke sini nanti
    public float durasiSerangan = 0.2f; // Seberapa lama hitbox aktif

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        
        // Pastikan area serang mati saat game mulai
        if(areaSerang != null) areaSerang.SetActive(false);
    }

    void balikbadan()
    {
        balik = !balik; 
        Vector3 karakter = transform.localScale; 
        karakter.x *= -1; 
        transform.localScale = karakter; 
    }

    void Update()
    {
        if (deteksitanah != null)
        {
            tanah = Physics2D.OverlapCircle(deteksitanah.position, jangkauan, targetlayer) != null;
        }
        else
        {
            tanah = false; 
        }

        float horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal > 0)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
            pindah = 1; 
        }
        else if (horizontal < 0)
        {
            rb.velocity = new Vector2(-speed, rb.velocity.y);
            pindah = -1; 
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            pindah = 0; 
        }

        if (tanah && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector2(rb.velocity.x, kecepatanlompat); 
        }

        if (pindah > 0 && balik)
        {
            balikbadan();
        }
        else if (pindah < 0 && !balik)
        {
            balikbadan();
        }

        // Serangan (Klik Kiri Mouse)
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(ProsesSerangan());
        }
    }

    // Menggunakan Coroutine untuk mengatur waktu aktif hitbox
    IEnumerator ProsesSerangan()
    {
        // 1. Mainkan Animasi
        if (anim != null) anim.SetTrigger("2_Attack");

        // 2. Aktifkan AreaSerang (Hitbox)
        if (areaSerang != null) areaSerang.SetActive(true);

        // 3. Tunggu sebentar (durasi sabetan)
        yield return new WaitForSeconds(durasiSerangan);

        // 4. Matikan kembali AreaSerang
        if (areaSerang != null) areaSerang.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        if (deteksitanah == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(deteksitanah.position, jangkauan);
    }
}