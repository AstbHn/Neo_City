using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ult : MonoBehaviour
{
    [SerializeField]
    private GameObject boooooooooooooooom;

    Animator animator;

    

    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(ultA());
    }

    IEnumerator ultA()
    {
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1);
        boooooooooooooooom.SetActive(true);
        yield return null;
        GameManager.isPause = false;
        yield return null;
        Destroy(gameObject);
    }
}
