using UnityEngine;

public class GarisFinish : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Selamat! Ksatria berhasil menyelesaikan level ini!");
            
            // Panggil GameManager untuk memunculkan layar menang
            FindObjectOfType<GameManager>().MunculkanLayarGameSelesai();
        }
    }
}