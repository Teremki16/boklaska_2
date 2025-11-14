using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] float speed;
    Transform target;

    private void Start()
    {
       target = FindObjectOfType<PlayerScript>().transform; 
    }

    private void Update()
    {
        if (target.position.y > transform.position.y)
        {
            Vector3 newPos = new Vector3(
                transform.position.x,
                target.position.y,
                transform.position.z
                );
            transform.position = Vector3.Lerp(transform.position, newPos, speed);
        }
    }
}
