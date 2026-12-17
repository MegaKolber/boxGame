using UnityEngine;

public class TruckGoal : MonoBehaviour
{
    public int truckIndex; // Set this in Inspector (0–19)

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindObjectOfType<GameManager>()
                .PlayerReachedTruck(truckIndex);
        }
    }
}