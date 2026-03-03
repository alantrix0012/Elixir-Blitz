using System.Collections.Generic;
using UnityEngine;
using FairyGUI;

public enum UIPanelType
{
    MainMenuPanel,
    SettingsPanel,
    LeaderboardPanel,
    GameHUDSPanel,
    PausePanel,
    GameOverPanel
}


public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    private Dictionary<UIPanelType, ScreenBase> screens =
        new Dictionary<UIPanelType, ScreenBase>();

    private ScreenBase currentScreen;
    public ScreenBase CurrentScreen => currentScreen;
    private const string PACKAGE = "FGUI_Tutorial";

    void Awake()
    {
        Instance = this;

        UIPackage.AddPackage("FGUI/FGUI");

        GRoot.inst.SetContentScaleFactor(
            1920, 1080,
            UIContentScaler.ScreenMatchMode.MatchHeight
        );

        RegisterScreens();

        Show(UIPanelType.MainMenuPanel);
    }

    void RegisterScreens()
    {
        screens[UIPanelType.MainMenuPanel] =
            new MainMenuController(PACKAGE);

        screens[UIPanelType.SettingsPanel] =
            new SettingsController(PACKAGE);

        screens[UIPanelType.LeaderboardPanel] =
            new LeaderboardPanelController(PACKAGE);

        screens[UIPanelType.GameHUDSPanel] =
            new GameHUDSController(PACKAGE);

        screens[UIPanelType.PausePanel] =
            new PausePanelController(PACKAGE);

        screens[UIPanelType.GameOverPanel] =
            new GameOverController(PACKAGE);
    }

    public void Show(UIPanelType type)
    {
        if (currentScreen != null)
            currentScreen.Hide();

        currentScreen = screens[type];
        currentScreen.Show();
    }
}
