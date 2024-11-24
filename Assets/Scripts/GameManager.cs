using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] int playerPoints;
    [SerializeField] int pointsPerEnemy;
    [SerializeField] int rondaActual;
    [SerializeField] float timerEntreRounds;
    [SerializeField] float maxTimerEntreRounds;
    [SerializeField] bool roundEnded;

    [SerializeField] GameObject player;

    [SerializeField] Spawner spawnerDown, spawnerLeft, spawnerRight;
    [SerializeField] int enemiesToSpawnDown, enemiesToSpawnLeft, enemiesToSpawnRight;

    [SerializeField] GameObject startCanvas, HUDCanvas, endCanvasWIN, endCanvasLOST;
    [SerializeField] TMP_Text pointsText, winResultPointsText, lostResultPointsText;

    Enemy aux;
    void Start()
    {
        timerEntreRounds = maxTimerEntreRounds;
        rondaActual = 0;
        roundEnded = false;
        playerPoints = 0;
        player.SetActive(false);

        spawnerDown.IsActive = false;
        spawnerLeft.IsActive = false;
        spawnerRight.IsActive = false;
        spawnerDown.EnemiesToSpawn = enemiesToSpawnDown;
        spawnerLeft.EnemiesToSpawn = enemiesToSpawnLeft;
        spawnerRight.EnemiesToSpawn = enemiesToSpawnRight;
    }

    // Update is called once per frame
    void Update()
    {
        if(rondaActual == 1)
        {
            spawnerLeft.IsActive = false;
            spawnerRight.IsActive = false;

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

            spawnerLeft.IsActive = true;
            spawnerRight.IsActive = true;

            if (spawnerLeft.EnemiesToSpawn <= 0 && spawnerRight.EnemiesToSpawn <= 0)
            {
                roundEnded = true;
            }
        }
        if(rondaActual == 3)
        {
            spawnerDown.IsActive = true;
            spawnerLeft.IsActive = true;
            spawnerRight.IsActive = true;

            if (spawnerDown.EnemiesToSpawn <= 0 && spawnerLeft.EnemiesToSpawn <= 0 && spawnerRight.EnemiesToSpawn <= 0)
            {
                //roundEnded = true;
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
                winResultPointsText.text = "Conseguiste " + playerPoints + " puntos";
                //Time.timeScale = 0f;
                player.SetActive(false);
                endCanvasWIN.SetActive(true);
                HUDCanvas.SetActive(false);
            }

            //Console.WriteLine("Te pasaste el videojogo");
        }

        if(roundEnded == true)
        {
            timerEntreRounds-= Time.deltaTime;
            if(timerEntreRounds < 0)
            {
                spawnerDown.EnemiesToSpawn = enemiesToSpawnDown;
                spawnerLeft.EnemiesToSpawn = enemiesToSpawnLeft;
                spawnerRight.EnemiesToSpawn = enemiesToSpawnRight;

                rondaActual++;
                roundEnded = false;
                timerEntreRounds = maxTimerEntreRounds;
            }
        }

        pointsText.text = "" + playerPoints;
    }
    public void AddPoints()
    {
        playerPoints += pointsPerEnemy;
    }

    public void StartGame()
    {
        player.SetActive(true);
        startCanvas.SetActive(false);
        HUDCanvas.SetActive(true);
        rondaActual = 1;
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }

    public void ExitFunction()
    {
        Application.Quit();
    }
}
