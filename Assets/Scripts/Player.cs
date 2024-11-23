using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] int HP = 5;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] bool moving = false;

    [SerializeField] Vector2 movement;
    [SerializeField] Vector2 mousePos;

    private Vector2 lookDir;

    [SerializeField] GameObject mirilla, gunObject;

    [SerializeField] Camera cam;

    Rigidbody2D rb;
    Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //Inputs
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mirilla.transform.position = mousePos;

        if(movement.magnitude != 0)
        {
            moving = true;
        }
        else
        {
            moving = false;
        }

        SetAnimator();

        if (movement.x > 0)
        {
            transform.rotation = new Quaternion(0, 0, 0, 0);
        }
        if (movement.x < 0)
        {
            transform.rotation = new Quaternion(0, 180, 0, 0);
        }
    }

    private void FixedUpdate()
    {
        //Movement   
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    void SetAnimator()
    {
        animator.SetFloat("x", movement.x);
        animator.SetFloat("y", movement.y);
        animator.SetBool("moving", moving);
    }

    void PlayerDied()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            HP--;
            if (HP <= 0)
            {
                PlayerDied();
            }
        }
    }
}
