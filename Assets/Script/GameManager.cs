using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Referensi UI")]
    public GameObject panelGameOver;
    public GameObject panelGameSelesai; // <-- 1. TAMBAHKAN BARIS INI

    public void MunculkanLayarGameOver()
    {
        panelGameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    // <-- 2. TAMBAHKAN FUNGSI BARU INI
    public void MunculkanLayarGameSelesai()
    {
        panelGameSelesai.SetActive(true); // Memunculkan layar menang
        Time.timeScale = 0f; // Menghentikan waktu game
    }

    public void TombolMainLagi()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }
}