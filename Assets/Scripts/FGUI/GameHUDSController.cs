using System.Collections;
using FairyGUI;
using UnityEngine;

public class GameHUDSController : ScreenBase
{
    public GameHUDSController(string package)
    {
        View = UIPackage
            .CreateObject(package, "GameHUDPanel")
            .asCom;

        GRoot.inst.AddChild(View);

        View.SetSize(GRoot.inst.width, GRoot.inst.height);
        View.AddRelation(GRoot.inst, RelationType.Size);

        View.visible = false;

        Init();
    }

    GTextField scoreText;
    private GTextField countDownText;
    GLoader miss1;
    GLoader miss2;
    GLoader miss3;

    void Init()
    {
        var pauseButton = View.GetChild("PauseButton").asButton;
        scoreText = View.GetChild("ScoreText").asTextField;
        var inputButton = View.GetChild("InputButton").asButton;
        countDownText = View.GetChild("CountDownText").asTextField;

        pauseButton.onClick.Add(OnPauseClicked);
        inputButton.onClick.Add(OnInputClicked);
        var missedItems = View.GetChild("MissedItems").asCom;
        countDownText.visible = false;

        miss1 = missedItems.GetChild("1").asLoader;
        miss2 = missedItems.GetChild("2").asLoader;
        miss3 = missedItems.GetChild("3").asLoader;
    }

    private void OnPauseClicked()
    {
        GameManager.Instance.PauseGame();
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    private void OnInputClicked()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        GameManager.Instance.OnScreenClicked();
    }

    public IEnumerator PlayCountdown(System.Action onComplete)
    {
        countDownText.visible = true;

        for (int i = 3; i > 0; i--)
        {
            countDownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }
        countDownText.scale = new Vector2(1.5f, 1.5f);
        countDownText.TweenScale(Vector2.one, 0.3f);

        countDownText.text = "GO!";
        yield return new WaitForSecondsRealtime(0.5f);

        countDownText.visible = false;

        onComplete?.Invoke();
    }

    protected override void OnShow()
    {
        ScoreManager.OnScoreChanged += UpdateScore;
        GameManager.Instance.OnMissChanged += UpdateMissUI;

        scoreText.text = ScoreManager.instance.GetScore().ToString();

        // Sync UI with current misses instead of resetting
        UpdateMissUI(GameManager.Instance.GetCurrentMisses());
    }

    protected override void OnHide()
    {
        ScoreManager.OnScoreChanged -= UpdateScore;
        GameManager.Instance.OnMissChanged -= UpdateMissUI;
    }

    private void UpdateScore(int newScore)
    {
        scoreText.text = newScore.ToString();
    }

    private void UpdateMissUI(int currentMisses)
    {
        ResetMissUI();

        if (currentMisses >= 1)
            ChangeLoader(miss3);

        if (currentMisses >= 2)
            ChangeLoader(miss2);

        if (currentMisses >= 3)
            ChangeLoader(miss1);
    }


    private void ChangeLoader(GLoader loader)
    {
        loader.url = "ui://FGUI_Tutorial/RedX";
    }

    public void ResetMissUI()
    {
        miss1.url = "ui://FGUI_Tutorial/BlueX";
        miss2.url = "ui://FGUI_Tutorial/BlueX";
        miss3.url = "ui://FGUI_Tutorial/BlueX";
    }

}
