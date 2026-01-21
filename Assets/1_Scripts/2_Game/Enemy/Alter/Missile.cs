using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    [SerializeField]
    private GameObject boomHole;

    [SerializeField]
    private Collider2D c2d;

    Animator animator;
    public bool act = false;
    private void Start()
    {
        animator = GetComponent<Animator>();
        boomHole = transform.GetChild(0).gameObject;
        c2d = transform.GetChild(0).GetComponent<Collider2D>();
    }
    private void Update()
    {
        if (!act)
        {
            StartCoroutine(Boom());
        }
    }
    public IEnumerator Boom()
    {
        act = true;
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .6f);
        boomHole.SetActive(true);
        yield return new WaitForSecondsRealtime(2.5f);
        act = false;
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            c2d.enabled = false;
        }
    }
}
