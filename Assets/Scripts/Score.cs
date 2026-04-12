using UnityEngine;

public class Score : MonoBehaviour
{
    // Singleton so any script can access it easily
    public static Score Instance;
    public PlayerBrain player;

    private float secondTimer;
    private int timeElapsed;

    private int currentScore = 0;
    private int currentKills = 0;

    // Points awarded per enemy type
    public int genericKillPoints = 10;
    public int droneKillPoints = 15;
    public int bruteKillPoints = 25;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Update()
    {
        secondTimer += Time.deltaTime;
        if(secondTimer >= 1)
        {
            timeElapsed++;
            secondTimer = 0;
            if (player) player.UpdateTime(timeElapsed);
        }
    }

    // Called when a generic enemy is killed
    public void OnGenericKilled()
    {
        AddScore(genericKillPoints);
        currentKills++;
    }

    // Called when a drone enemy is killed
    public void OnDroneKilled()
    {
        AddScore(droneKillPoints);
        currentKills++;
    }

    // Called when a brute enemy is killed
    public void OnBruteKilled()
    {
        AddScore(bruteKillPoints);
        currentKills++;
    }

    // Adds points and logs current score
    private void AddScore(int points)
    {
        currentScore += points;
        if (player) player.UpdateScore(currentScore);
    }

    // Returns current score for UI to read later
    public int GetScore()
    {
        return currentScore;
    }

    public int GetKills()
    {
        return currentKills;
    }
}
