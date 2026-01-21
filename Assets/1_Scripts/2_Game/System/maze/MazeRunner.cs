using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeRunner : MonoBehaviour
{
    EndTrigger endTrigger;
    MazeScript mazeScript;
    [SerializeField] private float rayDistance;
    [SerializeField]
    private LayerMask targetLayer;
    [SerializeField]
    private float distance;
    [SerializeField]
    SpriteRenderer sr;
    [SerializeField]
    private int deathCount;
    private bool clear;
    private bool Delay;
    private void Start()
    {
        endTrigger= FindObjectOfType<EndTrigger>();
        sr = GetComponent<SpriteRenderer>();
        mazeScript = FindObjectOfType<MazeScript>();
    }
    void Update()
    {
        if (deathCount == 3 && clear == false)
        {
            clear = true;
            endTrigger.isClear = true;
            Invoke("clearAct",1f);
        }
        if (mazeScript.mazeActing && clear == false && Delay==false)
            CheckObj();
        
    }
    private void CheckObj()
    {
        Vector2 dir = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow)) dir = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow)) dir = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) dir = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow)) dir = Vector2.right;

        if (dir != Vector2.zero)
        {
            Vector2 origin = (Vector2)transform.position + dir * distance;
            RaycastHit2D hit = Physics2D.Raycast(origin, dir, rayDistance, targetLayer);
            if (hit.collider != null)
            {
                Debug.Log("Hit 2D: " + hit.collider.name);
                if (hit.collider.CompareTag("Untagged"))
                {
                    transform.SetParent(hit.collider.transform);
                    transform.localPosition = Vector3.zero;
                }
                else {
                    Delay = true;
                    sr.color = Color.red;
                    Invoke("ResetPos",1f);
                    deathCount++;
                }
            }

            Debug.DrawRay(origin, dir * rayDistance, Color.green, 1f);
        }
    }
    private void clearAct() {
        StartCoroutine(endTrigger.clearMaze());
    }

    private void ResetPos() {
        mazeScript.SetPlayerSetParent();
        sr.color = Color.white;
        Delay = false;
    }
}
