using UnityEngine;

public class SoundManager : MonoBehaviour
{
  public static SoundManager Instance;

  // Player sounds
  public AudioClip playerTakeDamage;
  public AudioClip playerShoot;
  public AudioClip playerDeath;

  // Enemy sounds
  public AudioClip enemyTakeDamage;
  public AudioClip enemyShoot;
  public AudioClip enemyShootRocket;
  public AudioClip enemyShootBomb;
  public AudioClip bombDestroy;

  // Gem sounds
  public AudioClip gemSpawn;
  public AudioClip gemPickup;

  // Possess sounds
  public AudioClip possess;
  public AudioClip cantPossess;

  // Ambient sounds
  public AudioClip rain;
  public AudioClip wind;

  private AudioSource audioSource;

  void Awake()
  {
    if (Instance == null) Instance = this;
    else Destroy(gameObject);
  }

  void Start()
  {
    audioSource = GetComponent<AudioSource>();

    // Start ambient sounds on loop
    PlayAmbientLoop(rain);
    PlayAmbientLoop(wind);
  }

  // Non-positional sound
  private void PlaySound(AudioClip clip)
  {
    if (clip != null && audioSource != null)
    {
      audioSource.PlayOneShot(clip);
    }
  }

  // Positional sound at world position
  private void PlaySoundAtPosition(AudioClip clip, Vector3 position)
  {
    if (clip != null)
    {
      AudioSource.PlayClipAtPoint(clip, position);
    }
  }

  // Starts a looping ambient sound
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
    PlaySound(gemSpawn);
  }

  public void PlayGemPickup()
  {
    PlaySound(gemPickup);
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