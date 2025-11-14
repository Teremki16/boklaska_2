using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
  [SerializeField] private float speed = 10f;
    float dir;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        dir = Input.GetAxis("Horizontal");
        FindObjectOfType<GameController>().UpdateScore(transform.position);
    }
    void FixedUpdate()
    {
        Vector2 velocity = rb.velocity;
        velocity.x = dir * speed;
        rb.velocity = velocity;
    }

}
