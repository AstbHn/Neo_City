using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeScript : MonoBehaviour
{
    public bool mazeActing;
    [SerializeField]
    private GameObject mazeRunner;
    [SerializeField]
    private Sprite selena, danie;
    [SerializeField]
    private SpriteRenderer sr;
    [SerializeField]
    private GameObject[] mazeSlots;
    private void Start()
    {
        sr = mazeRunner.GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (mazeActing)
        {
            GameManager.isPause = true;
            changeplayer();
        }
    }

    private void changeplayer()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
            sr.sprite = sr.sprite==selena ? danie : selena;
    }

    public void SetPlayerSetParent() {
        int randomInt = UnityEngine.Random.Range(0,mazeSlots.Length);
        mazeRunner.transform.SetParent(mazeSlots[randomInt].transform);
        mazeRunner.transform.localPosition = Vector3.zero;
    }



}
