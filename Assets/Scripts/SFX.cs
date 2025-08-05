using UnityEngine;

public class SFX : MonoBehaviour
{
    private AudioSource audioSource;

    public AudioClip pressLoopSound;
    public AudioClip releaseLoopSound;
    public AudioClip unpressedSound;
    public AudioClip repressedSound;
    public AudioClip groundHitSound;
    public AudioClip respawnSound;
    public AudioClip deathSound;
    public AudioClip transitionInSound;
    public AudioClip transitionOutSound;
    public AudioClip jumpSound;
    public AudioClip victorySound;
    public AudioClip textSlideSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError($"[{nameof(SFX)}] No se encontró un AudioSource en {gameObject.name}. Asegúrate de agregar uno.");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayPressLoop(int volume)
    {
        audioSource.PlayOneShot(pressLoopSound, volume / 100f);
    }

    public void PlayReleaseLoop(int volume)
    {
        audioSource.PlayOneShot(releaseLoopSound, volume / 100f);

    }

    public void PlayUnpressedSound(int volume)
    {
        audioSource.PlayOneShot(unpressedSound, volume / 100f);
    }

    public void PlayRepressedSound(int volume)
    {
        audioSource.PlayOneShot(repressedSound, volume / 100f);
    }

    public void PlayGroundHitSound(int volume)
    {
        audioSource.PlayOneShot(groundHitSound, volume / 100f);
    }

    public void PlayDeathSound(int volume)
    {
        audioSource.PlayOneShot(deathSound, volume / 100f);
    }

    public void PlayRespawnSound(int volume)
    {

        audioSource.PlayOneShot(respawnSound, volume / 100f);
    }
    public void PlayTransitionInSound(int volume)
    {
        audioSource.PlayOneShot(transitionInSound, volume / 100f);
    }
    public void PlayTransitionOutSound(int volume)
    {
        audioSource.PlayOneShot(transitionOutSound, volume / 100f);
    }
    public void PlayJumpSound(int volume)
    {
        audioSource.PlayOneShot(jumpSound, volume / 100f);
    }
    public void PlayVictorySound(int volume)
    {
        audioSource.PlayOneShot(victorySound, volume / 100f);
    }
    public void PlayTextSlideSound(int volume)
    {
        audioSource.PlayOneShot(textSlideSound, volume / 100f);
    }

}
