using UnityEngine;

public class SoundManager : MonoBehaviour
{
  public static SoundManager Instance;

  public AudioClip playerTakeDamage;
  public AudioClip playerShoot;
  public AudioClip playerDeath;

  public AudioClip enemyTakeDamage;
  public AudioClip enemyShoot;
  public AudioClip enemyShootRocket;
  public AudioClip enemyShootBomb;
  public AudioClip bombDestroy;

  public AudioClip[] gemSpawnSounds;
  public AudioClip[] gemPickupSounds;

  public AudioClip genericSecondary;
  public AudioClip droneSecondary;
  public AudioClip bruteSecondary;

  public AudioClip possess;
  public AudioClip cantPossess;

  public AudioClip rain;
  public AudioClip wind;

  private Camera mainCamera;

  void Awake()
  {
    if (Instance == null) Instance = this;
    else Destroy(gameObject);
  }

  void Start()
  {
    mainCamera = Camera.main;
    PlayAmbientLoop(rain);
    PlayAmbientLoop(wind);
  }

  private void PlaySound(AudioClip clip)
  {
    if (clip == null) return;
    Vector3 position = mainCamera != null ? mainCamera.transform.position : Vector3.zero;
    AudioSource.PlayClipAtPoint(clip, position);
  }

  private void PlaySoundAtPosition(AudioClip clip, Vector3 position)
  {
    if (clip == null) return;
    AudioSource.PlayClipAtPoint(clip, position);
  }

  private void PlayAmbientLoop(AudioClip clip)
  {
    if (clip == null) return;
    GameObject ambientObj = new GameObject("AmbientSound_" + clip.name);
    ambientObj.transform.SetParent(transform);
    AudioSource ambientSource = ambientObj.AddComponent<AudioSource>();
    ambientSource.clip = clip;
    ambientSource.loop = true;
    ambientSource.spatialBlend = 0f;
    ambientSource.Play();
  }

  public void PlayPlayerTakeDamage()
  {
    PlaySound(playerTakeDamage);
  }

  public void PlayPlayerShoot()
  {
    PlaySound(playerShoot);
  }

  public void PlayPlayerDeath()
  {
    PlaySound(playerDeath);
  }

  public void PlayEnemyTakeDamage(Vector3 position)
  {
    PlaySoundAtPosition(enemyTakeDamage, position);
  }

  public void PlayEnemyShoot(Vector3 position)
  {
    PlaySoundAtPosition(enemyShoot, position);
  }

  public void PlayEnemyShootRocket(Vector3 position)
  {
    PlaySoundAtPosition(enemyShootRocket, position);
  }

  public void PlayEnemyShootBomb(Vector3 position)
  {
    PlaySoundAtPosition(enemyShootBomb, position);
  }

  public void PlayBombDestroy(Vector3 position)
  {
    PlaySoundAtPosition(bombDestroy, position);
  }

  public void PlayGemSpawn()
  {
    if (gemSpawnSounds == null || gemSpawnSounds.Length == 0) return;
    AudioClip randomClip = gemSpawnSounds[Random.Range(0, gemSpawnSounds.Length)];
    PlaySound(randomClip);
  }

  public void PlayGemPickup()
  {
    if (gemPickupSounds == null || gemPickupSounds.Length == 0) return;
    AudioClip randomClip = gemPickupSounds[Random.Range(0, gemPickupSounds.Length)];
    PlaySound(randomClip);
  }

  public void PlayGenericSecondary()
  {
    PlaySound(genericSecondary);
  }

  public void PlayDroneSecondary(Vector3 position)
  {
    PlaySoundAtPosition(droneSecondary, position);
  }

  public void PlayBruteSecondary()
  {
    PlaySound(bruteSecondary);
  }

  public void PlayPossess()
  {
    PlaySound(possess);
  }

  public void PlayCantPossess()
  {
    PlaySound(cantPossess);
  }
}