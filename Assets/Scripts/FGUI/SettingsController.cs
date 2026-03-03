using FairyGUI;
using UnityEngine;

public class SettingsController : ScreenBase
{

    public SettingsController(string package)
    {
        View = UIPackage
            .CreateObject(package, "SettingsPanel")
            .asCom;

        GRoot.inst.AddChild(View);

        View.SetSize(GRoot.inst.width, GRoot.inst.height);
        View.AddRelation(GRoot.inst, RelationType.Size);

        View.visible = false;
        Popup = View.GetChild("SettingsPopup").asCom;

        Init();
    }

    private GSlider mainVolSlider;
    private GSlider musicSlider;
    private GSlider sfxSlider;


    void Init()
    {
        mainVolSlider = Popup.GetChild("MainVolSlider").asSlider;
        musicSlider = Popup.GetChild("MusicVolSlider").asSlider;
        sfxSlider = Popup.GetChild("SFXVolSlider").asSlider;
        GButton backBtn = Popup.GetChild("BackButton").asButton;

        mainVolSlider.onChanged.Add(OnMainVolumeChanged);
        musicSlider.onChanged.Add(OnMusicVolumeChanged);
        sfxSlider.onChanged.Add(OnSFXVolumeChanged);

        backBtn.onClick.Add(OnBackClicked);
    }

    void OnMainVolumeChanged()
    {
        AudioManager.Instance.SetMainVolume((float)mainVolSlider.asSlider.value * 0.01f);
    }

    void OnMusicVolumeChanged()
    {
        AudioManager.Instance.SetMusicVolume((float)musicSlider.asSlider.value * 0.01f);
    }

    void OnSFXVolumeChanged()
    {
        AudioManager.Instance.SetSFXVolume((float)sfxSlider.asSlider.value * 0.01f);
    }

    void OnBackClicked()
    {
        UIManager.Instance.Show(UIPanelType.MainMenuPanel);
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    void SetSliderValuesFromPrefs()
    {
        // Temporarily disable callbacks
        mainVolSlider.onChanged.Clear();
        musicSlider.onChanged.Clear();
        sfxSlider.onChanged.Clear();

        mainVolSlider.value = AudioManager.Instance.GetMainVolume() * 100f;
        musicSlider.value = AudioManager.Instance.GetMusicVolume() * 100f;
        sfxSlider.value = AudioManager.Instance.GetSFXVolume() * 100f;

        // Re-add listeners
        mainVolSlider.onChanged.Add(OnMainVolumeChanged);
        musicSlider.onChanged.Add(OnMusicVolumeChanged);
        sfxSlider.onChanged.Add(OnSFXVolumeChanged);
    }

    protected override void OnShow()
    {
        SetSliderValuesFromPrefs();
        View.GetTransition("Show")?.Play();
    }


    protected override void OnHide()
    {
        View.GetTransition("Hide")?.Play();
    }

    public override void Hide()
    {
        var t = View.GetTransition("Hide");
        if (t != null)
        {
            t.Play(() =>
            {
                View.visible = false;
            });
        }
        else
        {
            View.visible = false;
        }
    }

}
