using UnityEngine;

public class Hazard : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        CheckContact(other);
    }

    void OnTriggerStay(Collider other)
    {
        // Check again while the player remains inside the hazard.
        CheckContact(other);
    }

    void CheckContact(Collider other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            gameManager.TakeDamage();
        }
    }
}