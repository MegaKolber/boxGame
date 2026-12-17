using UnityEngine;
using System.Collections;

public class BoxSpawner : MonoBehaviour
{
    public GameObject[] boxPrefabs;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            // Wait until the game/shift actually starts
            if (GameManager.Instance == null || !GameManager.Instance.GameStarted)
            {
                yield return null;
                continue;
            }

            float wait = GameManager.Instance.CurrentSpawnTime;
            yield return new WaitForSeconds(wait);

            // Check again after waiting, in case the player died during the wait
            if (GameManager.Instance == null || !GameManager.Instance.GameStarted)
                continue;

            if (boxPrefabs.Length == 0)
                continue;

            int index = Random.Range(0, boxPrefabs.Length);

            Instantiate(
                boxPrefabs[index],
                transform.position,
                transform.rotation
            );
        }
    }
}