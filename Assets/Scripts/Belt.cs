using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public Vector3 moveDirection = Vector3.forward;

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Package"))
        {
            if (!GameManager.Instance.GameStarted)
                return;

            float speed = GameManager.Instance.CurrentBeltSpeed;

            other.transform.Translate(
                moveDirection.normalized * speed * Time.deltaTime,
                Space.World
            );
        }
    }
}