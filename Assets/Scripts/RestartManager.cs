using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartManager : MonoBehaviour
{
  public Transform playerSpawnPoint;
  public PlayerBrain playerBrain;
  public ControllableBody playerStartBody;

  public void Restart()
  {
    GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
    foreach (GameObject enemy in enemies)
    {
      Destroy(enemy);
    }

    GameObject[] gems = GameObject.FindGameObjectsWithTag("Gem");
    foreach (GameObject gem in gems)
    {
      Destroy(gem);
    }

    GameObject[] projectiles = GameObject.FindGameObjectsWithTag("Projectile");
    foreach (GameObject projectile in projectiles)
    {
      Destroy(projectile);
    }

    playerStartBody.transform.position = playerSpawnPoint.position;

    if (Score.Instance != null)
    {
      Score.Instance.ResetScore();
    }

    playerBrain.gameObject.SetActive(true);
    playerBrain.Restart(playerStartBody);

    playerBrain.LossPanel.SetActive(false);

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;

    Time.timeScale = 1;
  }
}