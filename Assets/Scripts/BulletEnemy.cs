using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletEnemy : MonoBehaviour
{
    [SerializeField]
    private ObjectPoolEnemy objP;
    Animator animator;
    Rigidbody2D rb;

    private void OnDestroy()
    {

        objP.Pool.Clear();

    }
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void DestroyThisBullet()
    {
        objP?.Pool?.Release(this);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            animator.SetTrigger("hit");
        }
        else if (collision.CompareTag("wall"))
        {
            DestroyThisBullet();
        }
    }
}
