using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanielBullet : MonoBehaviour
{
    [SerializeField]
    private float fireSpeed;
    private bool vec;
    private void Start()
    {
        vec = transform.parent.localPosition.x > 0;
        Invoke("DelObj", .15f);
    }
    private void Update()
    {
        transform.position += (vec ? Vector3.right : Vector3.left) * fireSpeed * Time.deltaTime;
    }
    private void DelObj() { 
        Destroy(gameObject);
    }
}
 