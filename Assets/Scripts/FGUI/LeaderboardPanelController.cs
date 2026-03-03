using System.Collections.Generic;
using FairyGUI;
using UnityEngine;

[System.Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
}

public class LeaderboardPanelController : ScreenBase
{
    private GList leaderboardList;

    private List<LeaderboardEntry> entries =
        new List<LeaderboardEntry>();

    public LeaderboardPanelController(string package)
    {
        View = UIPackage
            .CreateObject(package, "LeaderboardPanel")
            .asCom;

        GRoot.inst.AddChild(View);

        View.SetSize(GRoot.inst.width, GRoot.inst.height);
        View.AddRelation(GRoot.inst, RelationType.Size);

        View.visible = false;
        Popup = View.GetChild("LeaderboardPopup").asCom;

        Init();
    }

    void Init()
    {
        var backBtn = Popup.GetChild("BackButton").asButton;
        backBtn.onClick.Add(OnBackClicked);

        leaderboardList = Popup.GetChild("LeaderboardList").asList;

        leaderboardList.itemRenderer = RenderItem;
    }

    void OnBackClicked()
    {
        UIManager.Instance.Show(UIPanelType.MainMenuPanel);
        SoundManager.Instance.PlaySound(SoundType.ButtonClick);
    }

    void ShowLeaderboard()
    {
        GenerateDummyData();

        entries.Sort((a, b) => b.score.CompareTo(a.score));

        leaderboardList.numItems = entries.Count;
    }

    void GenerateDummyData()
    {
        entries.Clear();

        entries.Add(new LeaderboardEntry { playerName = "John", score = 45 });
        entries.Add(new LeaderboardEntry { playerName = "Sarah", score = 62 });
        entries.Add(new LeaderboardEntry { playerName = "Mike", score = 52 });
        entries.Add(new LeaderboardEntry { playerName = "Emma", score = 30 });
        entries.Add(new LeaderboardEntry { playerName = "Alex", score = 70 });
        entries.Add(new LeaderboardEntry { playerName = "Amelia", score = 15 });
        entries.Add(new LeaderboardEntry { playerName = "Cooper", score = 49 });
        entries.Add(new LeaderboardEntry { playerName = "You", score = PlayerPrefs.GetInt("HIGH_SCORE", 0) });
        entries.Add(new LeaderboardEntry { playerName = "Slick", score = 7 });
        entries.Add(new LeaderboardEntry { playerName = "Luna", score = 55 });
        entries.Add(new LeaderboardEntry { playerName = "Charlie", score = 40 });
        entries.Add(new LeaderboardEntry { playerName = "Olivia", score = 60 });
    }

    void RenderItem(int index, GObject obj)
    {
        GComponent item = obj.asCom;
        LeaderboardEntry entry = entries[index];

        item.GetChild("Rank").asTextField.text =
            (index + 1).ToString();

        item.GetChild("Name").asTextField.text =
            entry.playerName;

        item.GetChild("Score").asTextField.text =
            entry.score.ToString();

        HighlightTopThree(item, index);

        // Highlight the user's text and reset for others
        if (entry.playerName == "You")
        {
            item.GetChild("BG").asImage.color = Color.green;
        }
        else
        {
            item.GetChild("Rank").asTextField.color = Color.white;
            item.GetChild("Name").asTextField.color = Color.white;
            item.GetChild("Score").asTextField.color = Color.white;
        }
    }

    void HighlightTopThree(GComponent item, int index)
    {
        var bg = item.GetChild("BG")?.asImage;

        if (bg == null) return;

        if (index == 0)
            bg.color = new Color(0.8f, 0.5f, 0.2f);
        else if (index == 1)
            bg.color = Color.yellow;
        else if (index == 2)
            bg.color = Color.gray;
        else
            bg.color = Color.white;
    }

    protected override void OnShow()
    {
        ShowLeaderboard();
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