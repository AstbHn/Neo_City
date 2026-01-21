using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmpBullet : MonoBehaviour
{
    private void Start()
    {
        Invoke("DelObj", .15f);
    }    
    private void DelObj()
    {
        Destroy(gameObject);
    }
}
