using UnityEngine;

public class CreditManager : MonoBehaviour
{
  // Singleton so any script can access it easily
  public static CreditManager Instance;

  public int credits = 0;
  public int creditCap = 100;

  void Awake()
  {
    // Only one CreditManager can exist at a time
    if (Instance == null) Instance = this;
    else Destroy(gameObject);
  }

  // Awards credits up to the cap
  public void AddCredits(int amount)
  {
    credits = Mathf.Min(credits + amount, creditCap);
    Debug.Log("Credits: " + credits + "/" + creditCap);
  }

  // Spends credits if enough are available, returns true if successful
  public bool SpendCredits(int amount)
  {
    if (credits >= amount)
    {
      credits -= amount;
      Debug.Log("Spent " + amount + " credits. Remaining: " + credits);
      return true;
    }
    Debug.Log("Not enough credits! Have: " + credits + " Need: " + amount);
    return false;
  }

  // Returns current credit amount for UI to read later
  public int GetCredits()
  {
    return credits;
  }
}