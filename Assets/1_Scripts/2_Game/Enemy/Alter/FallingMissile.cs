using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FallingMissile : MonoBehaviour
{
    [SerializeField]
    private GameObject fallingMissile;
    Collider2D c2d;
    Animator animator;
    SpriteRenderer sr;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        c2d = fallingMissile.GetComponent<Collider2D>();
        animator = fallingMissile.GetComponent<Animator>();
        StartCoroutine(MissileFalling());
    }
    IEnumerator MissileFalling() {
        yield return new WaitForSecondsRealtime(1f);
        sr.color = new Color(0, 0, 0, 0);
        fallingMissile.SetActive(true);
        yield return new WaitForSecondsRealtime(1.5f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            c2d.enabled = false;
        }
    }
}
