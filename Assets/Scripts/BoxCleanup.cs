using UnityEngine;

public class BoxCleanup : MonoBehaviour
{
    public float requiredDistance = 0.1f;
    public float timeBeforeDestroy = 5f;

    private Vector3 startPosition;
    private float timer = 0f;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (CompareTag("Player"))
            return;

        Vector3 currentPosition = transform.position;

        // Only care about XZ movement (ignore tiny Y jitter)
        Vector2 startXZ = new Vector2(startPosition.x, startPosition.z);
        Vector2 currentXZ = new Vector2(currentPosition.x, currentPosition.z);

        float distanceMoved = Vector2.Distance(startXZ, currentXZ);

        if (distanceMoved < requiredDistance)
        {
            timer += Time.deltaTime;

            if (timer >= timeBeforeDestroy)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            timer = 0f;

            // reset baseline so it tracks continuous progress
            startPosition = currentPosition;
        }
    }
}