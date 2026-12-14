using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [SerializeField] private AudioSource SFXObject;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void PlaySFXClip(AudioClip[] audioClip, Transform spawnTransform, float volume = 1f)
    {
        int randIndex = Random.Range(0, audioClip.Length);

        AudioSource audioSource = Instantiate(SFXObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip[randIndex];

        audioSource.volume = volume;

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }
}
