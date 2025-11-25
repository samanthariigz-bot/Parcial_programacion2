using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject targetPrefab;
    [SerializeField] float spawnInterval = 3f;
    [SerializeField] TargetBounds targetBounds;

    public bool isGameOver = false;

    void Start()
    {
        StartCoroutine(SpawnTargetsRoutine());
    }

    IEnumerator SpawnTargetsRoutine()
    {
        while (!isGameOver)
        {
            yield return new WaitForSeconds(spawnInterval);

            Vector3 spawnPosition = targetBounds.GetRandomPosition();
            Instantiate(targetPrefab, spawnPosition, Quaternion.identity);
        }
    }
}