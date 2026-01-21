using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TmpRazerScript : MonoBehaviour
{
    
    [SerializeField]
    private GameObject razerSection,boom;
    [SerializeField]
    private float speed;
    [SerializeField]
    private SpriteRenderer sr2;
    SpriteRenderer sr;
    public bool act = false;

    Collider2D c2d;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr2 =razerSection.GetComponent<SpriteRenderer>();
        c2d = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (!act) {
            StartCoroutine(RazerShot());
        }
    }

    IEnumerator RazerShot()
    {
        act = true;
        sr.color = new Color(1, 1, 0, 0);
        sr2.color = new Color(1, 0, 0, .2f);
        transform.localPosition = new Vector3(.5f,0,0);
        yield return new WaitForSeconds(1f);
        sr2.color = new Color(1,0,0,0);
        sr.color = new Color(1, 1, 0, 1);
        while (transform.localPosition.x > -.5f) {
            transform.position += Vector3.left * speed*Time.deltaTime;
            yield return null;
        }
        sr.color = new Color(1, 1, 0, 0);
        boom.SetActive(true);
        yield return new WaitForSeconds(1f);
        act = false;
        
        Destroy( razerSection.gameObject );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            c2d.enabled = false;
        }
    }

}

