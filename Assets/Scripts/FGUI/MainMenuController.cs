using FairyGUI;

public class MainMenuController : ScreenBase
{
    public MainMenuController(string package)
    {
        View = UIPackage
            .CreateObject(package, "MainMenuPanel")
            .asCom;

        GRoot.inst.AddChild(View);

        View.SetSize(GRoot.inst.width, GRoot.inst.height);
        View.AddRelation(GRoot.inst, RelationType.Size);

        View.visible = false;

        Init();
    }

    void Init()
    {
        var playBtn = View.GetChild("PlayButton").asButton;
        var settingsBtn = View.GetChild("SettingsButton").asButton;
        var leaderboardBtn = View.GetChild("LeaderboardButton").asButton;

        playBtn.onClick.Add(OnPlayClicked);
        settingsBtn.onClick.Add(OnSettingsClicked);
        leaderboardBtn.onClick.Add(OnLeaderboardClicked);
    }

    void OnPlayClicked()
    {
        GameManager.Instance.StartGame();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    void OnSettingsClicked()
    {
        UIManager.Instance.Show(UIPanelType.SettingsPanel);
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    void OnLeaderboardClicked()
    {
        UIManager.Instance.Show(UIPanelType.LeaderboardPanel);
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }
}
