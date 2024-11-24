using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Enemy : MonoBehaviour
{
    [SerializeField]
    private ObjectPoolEnemy objP;
    [SerializeField] int HP = 2;
    [SerializeField] float speed = 2f;
    [SerializeField] Player player;
    [SerializeField] Transform gunTransform;
    GameManager gm;

    [SerializeField] float shootTimer;
    [SerializeField] float shootCooldown;

    [SerializeField] float bulletSpeed;

    [SerializeField] GameObject enemyBulletPrefab;
    [SerializeField] GameObject shootingPointEnemy;

    [SerializeField] SoundController sController;

    [SerializeField] AudioClip audioShoot;

    Animator animator;

    private void OnDestroy()
    {

        objP?.Pool?.Clear();

    }
    // Start is called before the first frame update
    void Start()
    {
        player = FindAnyObjectByType<Player>();
        gm = FindAnyObjectByType<GameManager>();
        animator = GetComponent<Animator>();
        sController = FindAnyObjectByType<SoundController>();

        shootTimer = shootCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null)
        {
            Vector2 direction = (player.transform.position - transform.position).normalized;

            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }

        SetAnimationsEnemy();
        EnemyShoot();

       GirarGun();
    }

    void GirarGun()
    {
        Vector2 gunDirection = (player.transform.position - gunTransform.position).normalized;
        float angel = Mathf.Asin(gunDirection.x / Mathf.Sqrt(Mathf.Pow(gunDirection.x, 2) + Mathf.Pow(gunDirection.y, 2)));

        if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) >= 0 && transform.eulerAngles.y == 0)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, 90 - Mathf.Rad2Deg * angel);

        }
        else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) >= 0 && transform.eulerAngles.y == 0)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, -90 + Mathf.Rad2Deg * angel);

        }
        else if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) < 0 && transform.eulerAngles.y == 0)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, 180 - (90 + Mathf.Rad2Deg * angel));

        }
        else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) < 0 && transform.eulerAngles.y == 0)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, -180 + (90 + Mathf.Rad2Deg * angel));

        }
        if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) >= 0 && transform.eulerAngles.y == 180)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, 180 + (-90 + Mathf.Rad2Deg * angel));

        }
        else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) >= 0 && transform.eulerAngles.y == 180)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, 180 + (90 - Mathf.Rad2Deg * angel));

        }
        else if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) < 0 && transform.eulerAngles.y == 180)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, 180 + (-90 + Mathf.Rad2Deg * angel));

        }
        else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) < 0 && transform.eulerAngles.y == 180)
        {

            gunTransform.rotation = Quaternion.Euler(gunTransform.eulerAngles.x, gunTransform.eulerAngles.y, 180 + (90 - Mathf.Rad2Deg * angel));

        }
    }

    void EnemyShoot()
    {
        shootTimer -= Time.deltaTime;
        if(shootTimer < 0)
        {
            shootTimer = shootCooldown;
            Vector2 direction = (player.transform.position - transform.position).normalized;

            


            BulletEnemy bullet = objP.Pool.Get();
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();


            bullet.transform.position = shootingPointEnemy.transform.position;
            bullet.transform.right = shootingPointEnemy.transform.right;

            rb.AddForce(direction * bulletSpeed, ForceMode2D.Impulse);

            float randomPitch = Random.Range(0.8f, 1.2f);
            AudioSource x = sController.GetComponent<AudioSource>();
            x.pitch = randomPitch;
            sController.PlaySonido(audioShoot);
        }
    }

    void SetAnimationsEnemy()
    {
        if (player.transform.position.y > transform.position.y)
        {
            animator.SetFloat("y", 1);
        }
        else
        {
            animator.SetFloat("y", -1);
        }

        if (player.transform.position.x > transform.position.x)
        {
            transform.rotation = new Quaternion(0, 0, 0, 0);
        }
        else
        {
            transform.rotation = new Quaternion(0, 180, 0, 0);
        }
    }

    public void DestroyEnemy()
    {
        gm.AddPoints();
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            HP--;
            if(HP <= 0)
            {
                animator.SetTrigger("EnemyDeath");
            }
            else
            {
                animator.SetTrigger("EnemyHit");
            }
        }
    }
}
