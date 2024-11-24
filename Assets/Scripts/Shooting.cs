using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Shooting : MonoBehaviour
{
    [SerializeField]
    Animator anim;

    [SerializeField]
    ObjectPool objP;

    [SerializeField] Transform firePoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] bool reloading = false;
    [SerializeField] bool canShoot = true;
    [SerializeField] float shootCooldown;
    [SerializeField] float shootCooldownMax;
    [SerializeField]
    private float shootBufferTime = 0.2f;
    private float shootBufferCount;

    [SerializeField] int currentAmmo;
    [SerializeField] int maxAmmo;

    [SerializeField] Vector2 mousePos;
    [SerializeField] TMP_Text ammoText;

    [SerializeField] Camera cam;

    [SerializeField] GameManager gm;

    [SerializeField] SoundController sController;

    [SerializeField] AudioClip audioReload, audioShoot;

    private Vector2 lookDir;

    Player player;

    Rigidbody2D rb;

    Animator animator;
    [SerializeField]
    public float bulletForce = 20f;
    private void OnDestroy()
    {

        objP?.Pool?.Clear();

    }

    private void Start()
    {
        player = GetComponentInParent<Player>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        canShoot = true;
        currentAmmo = maxAmmo;
    }
    // Update is called once per frame
    void Update()
    {

        anim.SetInteger("bullet", currentAmmo);

        if (!gm.InPauseMenu)
        {
            mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

            if (Input.GetButtonDown("Fire1"))
            {
                shootBufferCount = shootBufferTime;
                //Shoot();

            }
            if(Input.GetKeyDown(KeyCode.R) || currentAmmo <= 0 && !reloading)
            {
                StartCoroutine(Reload());
            }

            if(shootCooldown > 0)
            {
                shootCooldown -= Time.deltaTime;
                canShoot = false;
            }
            else
            {
                canShoot = true;
            }

            if(shootBufferCount > 0 && canShoot && currentAmmo > 0)
            {
                Shoot();
                shootBufferCount = 0;

            }
            else if(shootBufferCount > 0)
            {

                shootBufferCount -= Time.deltaTime;

            }

            Vector2 gunDirection =  (cam.ScreenToWorldPoint(Input.mousePosition) - transform.position).normalized;
            float angel = Mathf.Asin(gunDirection.x / Mathf.Sqrt(Mathf.Pow(gunDirection.x, 2) + Mathf.Pow(gunDirection.y, 2)));

            if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) >=0 && player.transform.eulerAngles.y == 0)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 90 - Mathf.Rad2Deg * angel);

            }
            else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) >= 0 && player.transform.eulerAngles.y == 0)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, -90 + Mathf.Rad2Deg * angel);

            }
            else if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) < 0 && player.transform.eulerAngles.y == 0)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 180 - (90 + Mathf.Rad2Deg * angel));

            }
            else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) < 0 && player.transform.eulerAngles.y == 0)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, -180 + (90 + Mathf.Rad2Deg * angel));

            }
            if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) >= 0 && player.transform.eulerAngles.y == 180)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y,180 + (-90 + Mathf.Rad2Deg * angel));

            }
            else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) >= 0 && player.transform.eulerAngles.y == 180)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 180 + (90 - Mathf.Rad2Deg * angel));

            }
            else if (Mathf.Sign(gunDirection.y) >= 0 && Mathf.Sign(gunDirection.x) < 0 && player.transform.eulerAngles.y == 180)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 180 + (-90 + Mathf.Rad2Deg * angel));

            }
            else if (Mathf.Sign(gunDirection.y) < 0 && Mathf.Sign(gunDirection.x) < 0 && player.transform.eulerAngles.y == 180)
            {

                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 180 + (90 - Mathf.Rad2Deg * angel));

            }

            UpdateAmmoText();
        }
    }

    private void FixedUpdate()
    {
        lookDir = mousePos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        //rb.rotation = angle;
    }

    public void PlayAudioShoot()
    {
        
        float randomPitch = Random.Range(0.8f, 1.2f);
        AudioSource x = sController.GetComponent<AudioSource>();
        x.pitch = randomPitch;
        
        //x.Stop();
        sController.PlaySonido(audioShoot);
    }

    public void PlayAudioReload()
    {
        //float randomPitch = Random.Range(0.8f, 1.2f);
        //AudioSource x = sController.GetComponent<AudioSource>();
        //x.pitch = randomPitch;
        sController.PlaySonido(audioReload);
    }

    private void Shoot()
    {
        animator.Play("GunShoot");

        currentAmmo--;

        //yield return new WaitForSeconds(0.125f);

        shootCooldown = shootCooldownMax;

        Bullet bullet = objP.Pool.Get();
        Rigidbody2D bulletRB = bullet.GetComponent<Rigidbody2D>();

        bullet.transform.position = firePoint.position;
        bullet.transform.right = firePoint.right;
        //bulletRB.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
        bulletRB.AddForce(firePoint.right * bulletForce, ForceMode2D.Impulse);
    }
    IEnumerator Reload()
    {
        //StopAllCoroutines();
        //currentAmmo = 0;
        anim.SetTrigger("reload");
        reloading = true;
        animator.SetTrigger("reload");
        yield return new WaitForSeconds(0.5f);
        currentAmmo = maxAmmo;
        reloading = false;
    }
    void UpdateAmmoText()
    {
        ammoText.text = currentAmmo + " / " + maxAmmo;
    }
}
