using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int totalCoins = 8;
    public PlayerController player;
    public TMP_Text statusText;

    public float damageCooldown = 1.5f;
    public float respawnDelay = 0.8f;

    private int collectedCoins = 0;
    private int lives = 3;

    private float nextDamageTime;
    private Vector3 spawnPosition;

    private bool gameEnded = false;
    private bool isRespawning = false;
    private bool protectionDisplayed = false;

    void Start()
    {
        spawnPosition = player.transform.position;
        Debug.Log("Lives remaining: " + lives);
        UpdateDisplay();
    }

    void Update()
    {
        if (!gameEnded && !isRespawning &&
            protectionDisplayed && Time.time >= nextDamageTime)
        {
            protectionDisplayed = false;
            UpdateDisplay();
        }
    }

    void UpdateDisplay()
    {
        if (statusText == null)
            return;

        statusText.text =
            "Coins: " + collectedCoins + "/" + totalCoins +
            " | Lives: " + lives +
            "\nWASD / Arrows: Move | Shift: Run | Space: Jump";

        if (isRespawning)
        {
            statusText.text +=
                "\nYou hit a red hazard! Lost 1 life. Respawning...";
        }
        else if (protectionDisplayed)
        {
            statusText.text += "\nTemporary protection";
        }
    }

    public void CollectCoin()
    {
        if (gameEnded || isRespawning)
            return;

        collectedCoins++;

        Debug.Log("Coins collected: " +
                  collectedCoins + "/" + totalCoins);

        UpdateDisplay();

        if (collectedCoins >= totalCoins)
            StartCoroutine(EndGame("You Win!"));
    }

    public void TakeDamage()
    {
        // Ignore further contact during respawning or protection.
        if (gameEnded || isRespawning ||
            Time.time < nextDamageTime)
        {
            return;
        }

        lives--;
        Debug.Log("Lives remaining: " + lives);

        if (lives <= 0)
        {
            StartCoroutine(EndGame("Game Over!"));
            return;
        }

        StartCoroutine(RespawnPlayer());
    }

    IEnumerator RespawnPlayer()
    {
        isRespawning = true;
        protectionDisplayed = false;
        player.enabled = false;
        UpdateDisplay();

        yield return new WaitForSeconds(respawnDelay);

        // Disable the controller while teleporting the player.
        CharacterController controller =
            player.GetComponent<CharacterController>();

        controller.enabled = false;
        player.transform.position = spawnPosition;
        controller.enabled = true;

        // Protection begins after the player returns to spawn.
        nextDamageTime = Time.time + damageCooldown;
        protectionDisplayed = true;
        isRespawning = false;

        player.enabled = true;
        UpdateDisplay();
    }

    IEnumerator EndGame(string message)
    {
        gameEnded = true;
        Debug.Log(message);

        if (statusText != null)
        {
            statusText.text =
                message +
                "\nCoins: " + collectedCoins + "/" + totalCoins +
                " | Lives: " + lives +
                "\nClosing in 3 seconds...";
        }

        player.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        yield return new WaitForSeconds(3f);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}