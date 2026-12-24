using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public static AudioManager Instance;

    [SerializeField] private AudioSource source;
    private AudioClip[] clips;
    private Dictionary<string, AudioClip> sound = new Dictionary<string, AudioClip>();

    void Awake()
    {

        if(Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
        
        clips = Resources.LoadAll<AudioClip>("Sounds");

        foreach(AudioClip clip in clips) sound.Add(clip.name, clip);

    }

    public void Play(string name)
    {
        
        source.PlayOneShot(sound[name]);

    }

    public void SetVolume(float amount)
    {
        source.volume = amount;
    }

}
