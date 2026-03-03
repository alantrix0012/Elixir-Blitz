using System.Collections;
using System.Collections.Generic;
using FairyGUI;
using UnityEngine;

public class GameOverController : ScreenBase
{
    public GameOverController(string package)
    {
        View = UIPackage
            .CreateObject(package, "Game Over Panel")
            .asCom;

        GRoot.inst.AddChild(View);

        View.SetSize(GRoot.inst.width, GRoot.inst.height);
        View.AddRelation(GRoot.inst, RelationType.Size);

        View.visible = false;

        Init();
    }

    void Init()
    {
        var homeBtn = View.GetChild("HomeButton").asButton;
        var retryBtn = View.GetChild("RetryButton").asButton;

        homeBtn.onClick.Add(OnHomeClicked);
        retryBtn.onClick.Add(OnRetryClicked);
    }

    private void OnHomeClicked()
    {
        GameManager.Instance.GoToHome();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    private void OnRetryClicked()
    {
        GameManager.Instance.RetryGame();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    protected override void OnShow()
    {
        var scoreText = View.GetChild("Scorebox").asCom.GetChild("Score").asTextField;
        scoreText.text = "SCORE : " + ScoreManager.instance.GetScore().ToString();
    }
}
