using UnityEngine;

public class MusicManager : MonoBehaviour
{
    
    public static MusicManager Instance;

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip outro;

    void Awake()
    {
        
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

    }

    public void PlaySong()
    {
        
        source.Play();

        LeanTween.value(0f, 0.3f, 5f)
        .setOnUpdate((float v) =>
        {
            source.volume = v;
        });

    }

    public void FadeOut()
    {
        
        LeanTween.value(0.3f, 0f, 5f)
        .setOnUpdate((float v) =>
        {
            source.volume = v;
        });

    }

}
