using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireSectionScript : MonoBehaviour
{
    AlterBoss alterBoss;
    Transform[] children;
    SpriteRenderer sr;
    public bool act = false;
private void Start()
    {
        alterBoss =FindObjectOfType<AlterBoss>();
        sr = GetComponent<SpriteRenderer>();
        children = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i);
        }
        
    }
    private void Update()
    {
        if(!act)
            StartCoroutine(Boom());
    }
    public IEnumerator Boom() {
        act = true;
        sr.color = new Color(1, 0, 0, .2f);
        yield return new WaitForSecondsRealtime(1f);
        sr.color = new Color(1, 0, 0, 0);
        foreach (Transform t in children) { 
            t.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(.2f);
        }
        Debug.Log("¹Ýº¹¹® Å»Ãâ");
        yield return new WaitUntil(() => children[children.Length - 1].gameObject.activeSelf == false);
        yield return new WaitForSecondsRealtime(1f);
        alterBoss.skillReady = true;
        act = false;
        Destroy(gameObject);
    }

    
}
