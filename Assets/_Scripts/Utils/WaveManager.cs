using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public GameObject archerPrefab;
    public GameObject magePrefab;
    public GameObject knightPrefab;

    public Transform[] spawnPoints;

    private int waveNumber = 0;

    private void Start()
    {
        StartCoroutine(StartWaves());
    }

    IEnumerator StartWaves()
    {
        yield return new WaitForSeconds(3f);
        while (true)
        {
            waveNumber++;
            GameManager.Instance.waveCount = waveNumber;

            int enemyCount = 9 + (waveNumber - 1) * 3;


            for (int i = 0; i < enemyCount; i++)
            {
                SpawnRandomEnemy();
                yield return new WaitForSeconds(0.1f);
            }
            if (waveNumber % 5 == 0)
            {
                MultiplyEnemyHP(2);
            }
            IncreaseScore();
            yield return new WaitUntil(() => 
            GameObject.FindGameObjectsWithTag("Archer").Length == 0 &&
            GameObject.FindGameObjectsWithTag("Mage").Length == 0 &&
            GameObject.FindGameObjectsWithTag("Knight").Length == 0);


            yield return new WaitForSeconds(0.5f);
        }
    }

    void SpawnRandomEnemy()
    {
        GameObject enemyPrefab = GetRandomEnemyPrefab();
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    GameObject GetRandomEnemyPrefab()
    {
        int val = Random.Range(0, 3);
        switch (val)
        {
            case 0: return archerPrefab;
            case 1: return magePrefab;
            case 2: return knightPrefab;
            default: return knightPrefab;
        }
    }

    void MultiplyEnemyHP(int multiplier)
    {
        var archers = GameObject.FindGameObjectsWithTag("Archer");
        var mages = GameObject.FindGameObjectsWithTag("Mage");
        var knights = GameObject.FindGameObjectsWithTag("Knight");

        var enemies = new List<GameObject>();
        enemies.AddRange(archers);
        enemies.AddRange(mages);
        enemies.AddRange(knights);
        GameManager.Instance.enemyHealth *= multiplier;
        foreach (var e in enemies)
        {
            Enemy enemy = e.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.currentHealth = GameManager.Instance.enemyHealth;
            }
        }
    }
    void IncreaseScore()
    {
        var archers = GameObject.FindGameObjectsWithTag("Archer");
        var mages = GameObject.FindGameObjectsWithTag("Mage");
        var knights = GameObject.FindGameObjectsWithTag("Knight");

        var enemies = new List<GameObject>();
        enemies.AddRange(archers);
        enemies.AddRange(mages);
        enemies.AddRange(knights);
        foreach (var e in enemies) 
        {
            Enemy enemy= e.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.scoreGiven++;
            }
        }
    }
}
