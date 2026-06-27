using UnityEngine;

public class ProyektilSihir : MonoBehaviour
{
    public float kecepatan = 7f;
    public float waktuHancur = 3f;
    
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Memberikan daya dorong langsung ke depan saat peluru tercipta
        if (rb != null)
        {
            rb.velocity = transform.right * kecepatan;
        }

        // Peluru hancur otomatis setelah beberapa detik agar tidak membebani game
        Destroy(gameObject, waktuHancur);
    }

   void OnTriggerEnter2D(Collider2D collision)
    {
        // Jika peluru mengenai target bernama "Player"
        if (collision.CompareTag("Player"))
        {
            // PENTING: Panggil script DarahPlayer untuk mengurangi nyawa
            DarahPlayer darah = collision.GetComponent<DarahPlayer>();
            if (darah != null)
            {
                darah.KenaDamage();
            }
            
            Destroy(gameObject); // Peluru hancur setelah mengenai ksatria
        }
        // Jika peluru menabrak dinding/tanah (Layer Default)
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Default"))
        {
            Destroy(gameObject);
        }
    }
}