using UnityEngine;

public class Collectibles: MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Pickup collected!");
            Destroy(gameObject);
        }
    }

}
