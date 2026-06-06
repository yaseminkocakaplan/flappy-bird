using UnityEngine;

public class PipeMove : MonoBehaviour
{
    // Değişken adını belirledik
    public float moveSpeed = 5f;

    // Fonksiyon adını düzelttik: Update
    void Update()
    {
        // Tanımladığımız moveSpeed değişkenini burada kullandık
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
    }
}