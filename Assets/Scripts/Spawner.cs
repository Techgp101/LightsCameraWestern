using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] bool isActive = false;
    [SerializeField] float spawnTimer = 0f;
    [SerializeField] float maxSpawnTimer = 0f;

    [SerializeField] float xRange1, xRange2;
    [SerializeField] float yRange1, yRange2;

    [SerializeField] int enemiesToSpawn;

    [SerializeField] GameObject enemyPrefab;

    public bool IsActive { get => isActive; set => isActive = value; }
    public int EnemiesToSpawn { get => enemiesToSpawn; set => enemiesToSpawn = value; }

    // Start is called before the first frame update
    void Start()
    {
        spawnTimer = maxSpawnTimer;
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            spawnTimer -= Time.deltaTime;
            if(spawnTimer < 0f && enemiesToSpawn > 0)
            {
                SpawnEnemy();
                spawnTimer = maxSpawnTimer;
            }
        }
    }

    void SpawnEnemy()
    {
        enemiesToSpawn--;
        float xSpawnPositio = Random.Range(xRange1, xRange2);
        float ySpawnPositio = Random.Range(yRange1, yRange2);
        Transform spawnTransform = transform;
        GameObject enemy = Instantiate(enemyPrefab, transform.position + new Vector3(xSpawnPositio, ySpawnPositio, 0), transform.rotation);
    }
}
