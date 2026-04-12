using UnityEngine;

public class Score : MonoBehaviour
{
  public static Score Instance;

  private int currentScore = 0;
  private int totalKills = 0;
  private PlayerBrain playerBrain;

  void Awake()
  {
    if (Instance == null) Instance = this;
    else Destroy(gameObject);
  }

  void Start()
  {
    playerBrain = FindFirstObjectByType<PlayerBrain>();
  }

  // Called when a gem is picked up, adds to score
  public void AddScore(int amount)
  {
    currentScore += amount;
    Debug.Log("Score: " + currentScore);
    if (playerBrain != null) playerBrain.UpdateScore(currentScore);
  }

  // Called when an enemy dies, tracks kills for difficulty
  public void RegisterKill()
  {
    totalKills++;
    Debug.Log("Kills: " + totalKills);
  }

  // Returns current score for UI
  public int GetScore()
  {
    return currentScore;
  }

  // Returns kill count for difficulty scaling
  public int GetKills()
  {
    return totalKills;
  }

  public void ResetScore()
  {
    currentScore = 0;
    totalKills = 0;
    if (playerBrain != null) playerBrain.UpdateScore(0);
  }
}

