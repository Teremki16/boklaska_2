using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlatformScript : MonoBehaviour
{
[SerializeField] float jumpForse = 10f;
    [SerializeField] bool isCrash = false;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.y <= 0f)
        {
            Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
               rb .velocity = Vector2.up * jumpForse;
                if (isCrash)
                {
                    SpriteRenderer[] r = GetComponentsInChildren<SpriteRenderer>();
                    for (int i = 0; i < r.Length; i++)
                    {
                        r[i].color = new Color(1f, 1f, 1f, 0.5f);
                    }
                    Destroy(gameObject, 0.5f);
                }
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.GetComponent<Rigidbody2D>().velocity.y > 0f) return;
            SpriteRenderer[] r = GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < r.Length; i++)
            {
                r[i].color = new Color(1f, 1f, 1f, 0.5f);
            }
            Destroy(gameObject, 0.5f);
        }         
    }
}