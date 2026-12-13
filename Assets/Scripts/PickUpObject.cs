using UnityEngine;

public class PickUpObject : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Flashlight"))
        {
            Debug.Log("You interacted with a flashlight!");
        }
    }
}
