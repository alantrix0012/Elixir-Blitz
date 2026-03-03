using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Exposed Parameter Names")]
    [SerializeField] private string masterVolumeParam = "MasterVolume";
    [SerializeField] private string musicVolumeParam = "MusicVolume";
    [SerializeField] private string sfxVolumeParam = "SFXVolume";

    private const string MASTER_KEY = "MASTER_VOLUME";
    private const string MUSIC_KEY = "MUSIC_VOLUME";
    private const string SFX_KEY = "SFX_VOLUME";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadVolumes();
    }

    public void SetMainVolume(float value)
    {
        SetVolume(masterVolumeParam, value);
        PlayerPrefs.SetFloat(MASTER_KEY, value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume(musicVolumeParam, value);
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume(sfxVolumeParam, value);
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    private void SetVolume(string parameter, float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(parameter, dB);
    }

    public float GetMainVolume()
    {
        return PlayerPrefs.GetFloat("MASTER_VOLUME", 1f);
    }

    public float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat("MUSIC_VOLUME", 1f);
    }

    public float GetSFXVolume()
    {
        return PlayerPrefs.GetFloat("SFX_VOLUME", 1f);
    }


    private void LoadVolumes()
    {
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        SetMainVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }
}
