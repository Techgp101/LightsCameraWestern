using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.UI;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject cora1;
    [SerializeField]
    GameObject cora2;
    [SerializeField]
    GameObject cora3;
    [SerializeField]
    AudioSource sonidos;
    [SerializeField]
    Slider slider;

    [SerializeField] int playerPoints;
    [SerializeField] int pointsPerEnemy;
    [SerializeField] int rondaActual;
    [SerializeField] float timerEntreRounds;
    [SerializeField] float maxTimerEntreRounds;
    [SerializeField] bool roundEnded;

    [SerializeField] GameObject player;

    [SerializeField] Spawner spawnerDown, spawnerLeft, spawnerRight;
    [SerializeField] int enemiesToSpawnDown1, enemiesToSpawnLeft1, enemiesToSpawnRight1;
    [SerializeField] int enemiesToSpawnDown2, enemiesToSpawnLeft2, enemiesToSpawnRight2;
    [SerializeField] int enemiesToSpawnDown3, enemiesToSpawnLeft3, enemiesToSpawnRight3;

    [SerializeField] GameObject startCanvas, HUDCanvas, endCanvasWIN, endCanvasLOST1, endCanvasLOST2, pauseCanvas;
    [SerializeField] TMP_Text pointsText, winResultPointsText, lostResultPointsText1, lostResultPointsText2;

    private bool inPauseMenu;

    Enemy aux;

    AudioSource audioSource;

    public bool InPauseMenu { get => inPauseMenu; set => inPauseMenu = value; }

    void Start()
    {
        slider.value = 0.25f;

        cora1.SetActive(true);cora2.SetActive(true);cora3.SetActive(true);

        inPauseMenu = false;
        audioSource = GetComponent<AudioSource>();
        timerEntreRounds = maxTimerEntreRounds;
        rondaActual = 0;
        roundEnded = false;
        playerPoints = 0;
        player.SetActive(false);

        spawnerDown.IsActive = false;
        spawnerLeft.IsActive = false;
        spawnerRight.IsActive = false;
        spawnerDown.EnemiesToSpawn = enemiesToSpawnDown1;
        spawnerLeft.EnemiesToSpawn = enemiesToSpawnLeft1;
        spawnerRight.EnemiesToSpawn = enemiesToSpawnRight1;
    }

    // Update is called once per frame
    void Update()
    {
        audioSource.volume = slider.value;
        sonidos.volume = slider.value;

        if (player.GetComponent<Player>().HP1 == 3)
        {
            cora1.SetActive(true); cora2.SetActive(true); cora3.SetActive(true);
        }
        else if (player.GetComponent<Player>().HP1 == 2)
        {
            cora1.SetActive(true); cora2.SetActive(true); cora3.SetActive(false);
        }
        else if (player.GetComponent<Player>().HP1 == 1)
        {
            cora1.SetActive(true); cora2.SetActive(false); cora3.SetActive(false);
        }
        else if (player.GetComponent<Player>().HP1 == 0)
        {
            cora1.SetActive(false); cora2.SetActive(false); cora3.SetActive(false);
        }
        if (rondaActual == 1)
        {
            spawnerLeft.IsActive = false;
            spawnerRight.IsActive = false;

            if(!spawnerDown.IsActive)
            spawnerDown.EnemiesToSpawn = enemiesToSpawnDown1;

            spawnerDown.IsActive = true;

            aux = FindAnyObjectByType<Enemy>();
            if (aux == null && spawnerDown.EnemiesToSpawn <= 0)
            {
                roundEnded = true;
            }
            //if (spawnerDown.EnemiesToSpawn <= 0)
            //{
            //    roundEnded = true;
            //}
        }
        if(rondaActual == 2)
        {
            spawnerDown.IsActive = false;

            if (!spawnerRight.IsActive)
            {
                spawnerDown.EnemiesToSpawn = enemiesToSpawnDown3;
                spawnerLeft.EnemiesToSpawn = enemiesToSpawnLeft3;
                spawnerRight.EnemiesToSpawn = enemiesToSpawnRight3;
            }

            spawnerDown.IsActive = true;
            //spawnerLeft.IsActive = true;
            spawnerRight.IsActive = true;


            aux = FindAnyObjectByType<Enemy>();
            if (spawnerLeft.EnemiesToSpawn <= 0 && spawnerRight.EnemiesToSpawn <= 0 && aux == null)
            {
                roundEnded = true;
            }
        }
        if(rondaActual == 3)
        {
            
            if (!spawnerLeft.IsActive)
            {
                spawnerDown.EnemiesToSpawn = enemiesToSpawnDown3;
                spawnerLeft.EnemiesToSpawn = enemiesToSpawnLeft3;
                spawnerRight.EnemiesToSpawn = enemiesToSpawnRight3;
            }

            spawnerDown.IsActive = true;
            spawnerLeft.IsActive = true;
            spawnerRight.IsActive = true;

            aux = FindAnyObjectByType<Enemy>();
            if (spawnerDown.EnemiesToSpawn <= 0 && spawnerLeft.EnemiesToSpawn <= 0 && spawnerRight.EnemiesToSpawn <= 0 && aux == null)
            {
                roundEnded = true;
                rondaActual = 4;
            }
        }

        if(rondaActual == 4)
        {
            spawnerDown.IsActive = false;
            spawnerLeft.IsActive = false;
            spawnerRight.IsActive = false;

            aux = FindAnyObjectByType<Enemy>();
            if(aux == null)
            {
                winResultPointsText.text = "" + playerPoints + " pts";
                //Time.timeScale = 0f;
                player.SetActive(false);
                endCanvasWIN.SetActive(true);
                HUDCanvas.SetActive(false);
            }

            //Console.WriteLine("Te pasaste el videojogo");
        }

        if(roundEnded == true)
        {
            spawnerLeft.IsActive = false;
            timerEntreRounds -= Time.deltaTime;
            if(timerEntreRounds < 0)
            {
                //spawnerDown.EnemiesToSpawn = enemiesToSpawnDown;
                //spawnerLeft.EnemiesToSpawn = enemiesToSpawnLeft;
                //spawnerRight.EnemiesToSpawn = enemiesToSpawnRight;

                rondaActual++;
                roundEnded = false;
                timerEntreRounds = maxTimerEntreRounds;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!inPauseMenu)
            {
                pauseCanvas.GetComponent<Image>().color = Color.white;
                InPauseMenu = true;
                pauseCanvas.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                StartCoroutine(ResumeGame2());
            }
        }

        pointsText.text = "" + playerPoints;
    }
    public void AddPoints()
    {
        playerPoints += pointsPerEnemy;
    }

    public void ResumeGame()
    {
        StartCoroutine(ResumeGame2());
    }

    IEnumerator ResumeGame2()
    {
        pauseCanvas.GetComponent<Image>().color = Color.black;
        yield return new WaitForSecondsRealtime(0.1f);
        InPauseMenu = false;
        pauseCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        StartCoroutine(StartGame2());
    }

    IEnumerator StartGame2()
    {
        startCanvas.GetComponent<Image>().color = Color.black;
        yield return new WaitForSeconds(0.1f);
        audioSource.enabled = true;
        player.SetActive(true);
        startCanvas.SetActive(false);
        HUDCanvas.SetActive(true);
        rondaActual = 1;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void ExitFunction()
    {
        Application.Quit();
    }

    public void PlayerDied()
    {
        HUDCanvas.SetActive(false);
        if(rondaActual < 3)
        {
            endCanvasLOST1.SetActive(true);
            lostResultPointsText1.text = "" + playerPoints + " pts";
        }
        else
        {
            endCanvasLOST2.SetActive(true);
            lostResultPointsText2.text = "" + playerPoints + " pts";
        }
    }
}
