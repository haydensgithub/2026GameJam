using UnityEngine;

public class Gem : MonoBehaviour
{
  public int creditValue = 5;
  public float magnetizeRadius = 10f;
  public float magnetizeSpeed = 8f;
  public float restDuration = 1f;
  public float lifetime = 10f;

  private PlayerBrain playerBrain;
  private bool ismagnetizing = false;
  private float restTimer = 0f;
  private float lifetimeTimer = 0f;

  void Start()
  {
    // Find the player brain to track current body
    playerBrain = FindFirstObjectByType<PlayerBrain>();
  }

  void Update()
  {
    // Destroy gem if it hasnt been picked up in time
    lifetimeTimer += Time.deltaTime;
    if (lifetimeTimer >= lifetime)
    {
      Destroy(gameObject);
      return;
    }

    // Wait in place before magnetizing
    if (!ismagnetizing)
    {
      restTimer += Time.deltaTime;
      if (restTimer >= restDuration)
      {
        ismagnetizing = true;
      }
      return;
    }

    if (playerBrain == null || playerBrain.currentBody == null) return;

    // Always track the current possessed body
    Transform playerTransform = playerBrain.currentBody.transform;
    float distance = Vector3.Distance(transform.position, playerTransform.position);

    // Magnetize when player is within radius
    if (distance <= magnetizeRadius)
    {
      Vector3 direction = (playerTransform.position - transform.position).normalized;
      transform.position += direction * magnetizeSpeed * Time.deltaTime;
    }
  }

  // Called when gem touches the player body
  void OnTriggerEnter(Collider other)
  {
    ControllableBody body = other.GetComponentInParent<ControllableBody>();
    if (body != null && body.IsPossessed())
    {
      if (CreditManager.Instance != null)
      {
        CreditManager.Instance.AddCredits(creditValue);
      }
      Destroy(gameObject);
    }
  }

  // Spawns a gem at the given position with a set credit value
  public static void SpawnGem(GameObject gemPrefab, Vector3 position, int value)
  {
    if (gemPrefab == null) return;
    GameObject gem = Instantiate(gemPrefab, position, Quaternion.identity);
    Gem gemScript = gem.GetComponent<Gem>();
    if (gemScript != null) gemScript.creditValue = value;
  }
}