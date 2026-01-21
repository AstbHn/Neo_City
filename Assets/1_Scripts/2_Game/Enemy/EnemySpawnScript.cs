using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnScript : MonoBehaviour
{
    CardKeyHologram cardKey;
    CrossGateHologram crossGate;
    [SerializeField]
    private GameObject spawnEnemy;
    [SerializeField]
    private int spawnAmount;
    [SerializeField]
    private float spawnDelay;
    [SerializeField]
    private bool spawnB, spawnStartA, spawnStartB;

    private void Start()
    {
        cardKey = FindObjectOfType<CardKeyHologram>();
        crossGate = FindObjectOfType<CrossGateHologram>();
    }
    private void Update()
    {
        if (spawnB == false && spawnStartA == false && crossGate.crossGateGuideNum>=2) { 
            spawnStartA= true; Spawn();
        }
        if (spawnB && spawnStartB == false && cardKey.cardKeyGuideNum >= 2) { 
            spawnStartB= true; Spawn();
        }
    }
    public void Spawn(){
        Invoke("Spawn", spawnDelay);
        if (gameObject.transform.childCount < spawnAmount)
        {
            if (GameManager.isPause) return;
            Instantiate(spawnEnemy, this.transform.position, Quaternion.identity, this.transform);            
        }
    }
}
