using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BirdMove : MonoBehaviour
{
    public float BirdSpeed;
    Rigidbody2D rb;
    public TextMeshProUGUI ScoreText;
    public float Score;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * BirdSpeed;
        }

        // Eğer ScoreText Inspector'dan sürüklenip bırakılmadıysa hata vermemesi için kontrol ekledik
        if (ScoreText != null)
        {
            ScoreText.text = Score.ToString();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // "tag" harfi küçük yazılmalıdır
        if (collision.gameObject.CompareTag("ScoreArea"))
        {
            Score++;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "DeathArea") 
        {
            SceneManager.LoadScene(0);
        
        }
    }
}