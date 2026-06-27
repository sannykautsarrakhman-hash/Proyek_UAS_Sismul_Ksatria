using UnityEngine;

public class KameraIkut : MonoBehaviour
{
    public Transform target; // Kolom untuk objek knight
    public float kecepatanKamera = 5f; // Semakin besar, semakin cepat kamera menyusul
    public Vector3 offset = new Vector3(0, 2f, -10f); // Jarak kamera. Z harus -10!

    void LateUpdate()
    {
        // Pastikan target sudah diisi di Inspector agar tidak error
        if (target != null)
        {
            // Menentukan posisi tujuan kamera (posisi knight ditambah jarak offset)
            Vector3 posisiTujuan = target.position + offset;

            // Vector3.Lerp membuat pergerakan mulus dari titik A ke titik B
            transform.position = Vector3.Lerp(transform.position, posisiTujuan, kecepatanKamera * Time.deltaTime);
        }
    }
}