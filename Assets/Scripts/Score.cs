using UnityEngine;

public class Score : MonoBehaviour
{
  public static Score Instance;

  private int currentScore = 0;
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

  // Adds points to the score and updates the UI
  public void AddScore(int amount)
  {
    currentScore += amount;
    Debug.Log("Score: " + currentScore);
    if (playerBrain != null) playerBrain.UpdateScore(currentScore);
  }

  // Returns current score for UI
  public int GetScore()
  {
    return currentScore;
  }

  // Returns current score as kills for difficulty scaling
  public int GetKills()
  {
    return currentScore;
  }
}