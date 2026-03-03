using FairyGUI;
using UnityEngine;

public class PausePanelController : ScreenBase
{
    public PausePanelController(string package)
    {
        View = UIPackage
            .CreateObject(package, "Pause Panel")
            .asCom;

        GRoot.inst.AddChild(View);

        View.SetSize(GRoot.inst.width, GRoot.inst.height);
        View.AddRelation(GRoot.inst, RelationType.Size);

        View.visible = false;
        Popup = View.GetChild("PausePopup").asCom;

        Init();
    }

    private void Init()
    {
        var playButton = Popup.GetChild("PlayButton").asButton;
        var homeButton = Popup.GetChild("HomeButton").asButton;
        var retryButton = Popup.GetChild("RetryButton").asButton;

        playButton.onClick.Add(OnPlayClicked);
        homeButton.onClick.Add(OnHomeClicked);
        retryButton.onClick.Add(OnRetryClicked);
    }

    void OnPlayClicked()
    {
        GameManager.Instance.ResumeGame();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    void OnHomeClicked()
    {
        GameManager.Instance.GoToHome();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    void OnRetryClicked()
    {
        GameManager.Instance.RetryGame();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    protected override void OnShow()
    {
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
