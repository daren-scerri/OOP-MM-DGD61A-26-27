using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public List<EnemySO> enemyTypeList = new List<EnemySO>();

    [SerializeField] float enemySpawnInterval = 1.0f; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while(true)
        {
            int enemyChoice = Random.Range(0,enemyTypeList.Count);
            float spawnPosX = Random.Range(GameData.XMin, GameData.XMax);

            Vector3 enemySpawnPos = new Vector3(spawnPosX, GameData.YMax, 0);
            GameObject enemyInstance = Instantiate(enemyTypeList[enemyChoice].enemyPrefab, enemySpawnPos, Quaternion.identity);
            enemyInstance.GetComponent<Enemy>().speed = enemyTypeList[enemyChoice].speed;
            enemyInstance.GetComponent<Enemy>().strength = enemyTypeList[enemyChoice].strength;
            enemyInstance.GetComponent<Enemy>().hitpoints = enemyTypeList[enemyChoice].hitpoints;

            yield return new WaitForSeconds(enemySpawnInterval);
        }
    }


}
