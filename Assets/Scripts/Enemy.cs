using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Enemy : MonoBehaviour
{
    [SerializeField] int HP = 2;
    [SerializeField] float speed = 2f;
    [SerializeField] Player player;
    // Start is called before the first frame update
    void Start()
    {
        player = FindAnyObjectByType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null)
        {
            Vector2 direction = (player.transform.position - transform.position).normalized;

            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }   
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            HP--;
            if(HP <= 0)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
