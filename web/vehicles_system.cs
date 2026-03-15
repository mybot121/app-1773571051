
using UnityEngine;

public class VehicleSystem : MonoBehaviour
{
    public Transform playerSeat;

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Press E to enter vehicle");
        }
    }
}
