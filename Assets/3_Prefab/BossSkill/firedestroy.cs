using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firedestroy : MonoBehaviour
{
    Collider2D c2d;

    void Start()
    {
        c2d = GetComponent<Collider2D>();
        Destroy(gameObject, 1f);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            c2d.enabled = false;
        }
    }
}
