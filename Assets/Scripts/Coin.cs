using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameManager gameManager;
    public float rotationSpeed = 90f;

    private bool collected = false;

    void Update()
    {
        // Spin around the world's vertical axis.
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );
    }

    void OnTriggerEnter(Collider other)
    {
        // Only the player can collect this coin, and only once.
        if (collected || other.GetComponent<PlayerController>() == null)
            return;

        collected = true;
        gameManager.CollectCoin();
        gameObject.SetActive(false);
    }
}