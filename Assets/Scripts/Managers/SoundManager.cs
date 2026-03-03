using UnityEngine;
using System.Collections.Generic;

public enum SoundType
{
    ButtonClick,
    Potion1Collect,
    Potion2Collect,
    PoisonExplosion,
    GameOver,
    Miss,
    PopupOpen
}

[System.Serializable]
public class SoundData
{
    public SoundType soundType;
    public AudioClip clip;
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Library")]
    [SerializeField] private List<SoundData> sounds;

    private Dictionary<SoundType, AudioClip> soundDictionary;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializeDictionary();
    }

    private void InitializeDictionary()
    {
        soundDictionary = new Dictionary<SoundType, AudioClip>();

        foreach (var sound in sounds)
        {
            if (!soundDictionary.ContainsKey(sound.soundType))
            {
                soundDictionary.Add(sound.soundType, sound.clip);
            }
        }
    }

    public void PlaySound(SoundType type)
    {
        if (soundDictionary.TryGetValue(type, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void StopAllSounds()
    {
        sfxSource.Stop();
    }
}
