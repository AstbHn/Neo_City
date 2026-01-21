using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateOpen : MonoBehaviour
{
    [SerializeField]
    private CrossGateHologram crossGateHologram;
    Animator animator;
    private bool open;
    Collider2D c2d;

    private void Start()
    {
        c2d = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (crossGateHologram != null && crossGateHologram.crossGateGuideNum == 3 && open ==false) {
            open = true;
            animator.SetTrigger("Open");
            c2d.enabled = false;
        }
    }
}
