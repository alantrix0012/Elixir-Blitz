using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public GameState CurrentState { get; private set; }

    [SerializeField] private PotionSpawner spawner;
    [SerializeField] private PotMovement pot;
    [SerializeField] private int maxMisses = 3;

    private int currentMisses = 0;

    public System.Action<int> OnMissChanged;


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        SetState(GameState.MainMenu);
        MusicManager.Instance.PlayHomeMusic();
    }

    public void StartGame()
    {
        currentMisses = 0;
        OnMissChanged?.Invoke(currentMisses);

        ScoreManager.instance.ResetScore();
        spawner.InitializeSpawner();
        pot.ResetPot();

        UIManager.Instance.Show(UIPanelType.GameHUDSPanel);
        SetState(GameState.Paused);
        StartCoroutine(StartCountdown());


        MusicManager.Instance.PlayGameplayMusic();
    }

    public void GameOver()
    {
        if (CurrentState != GameState.Playing)
            return;

        ScoreManager.instance.CheckForHighScore();

        SetState(GameState.GameOver);

        MusicManager.Instance.PlayGameOverMusic();
        UIManager.Instance.Show(UIPanelType.GameOverPanel);
    }

    public void GameOverWithDelay(float delay)
    {
        if (CurrentState != GameState.Playing)
            return;

        StartCoroutine(GameOverRoutine(delay));
    }

    private IEnumerator GameOverRoutine(float delay)
    {
        SetState(GameState.Paused);
        pot.collectEffect.Play();
        SoundManager.Instance.PlaySound(SoundType.PoisonExplosion);

        yield return new WaitForSeconds(delay);

        ScoreManager.instance.CheckForHighScore();

        SetState(GameState.GameOver);

        MusicManager.Instance.PlayGameOverMusic();
        UIManager.Instance.Show(UIPanelType.GameOverPanel);
    }

    private IEnumerator StartCountdown()
    {
        yield return null;

        var hud = UIManager.Instance.CurrentScreen as GameHUDSController;

        if (hud != null)
        {
            yield return hud.PlayCountdown(() =>
            {
                SetState(GameState.Playing);
            });
        }
    }

    public void OnScreenClicked()
    {
        pot.HandleInput();
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        SetState(GameState.Paused);
        UIManager.Instance.Show(UIPanelType.PausePanel);
    }

    public void ResumeGame()
    {
        UIManager.Instance.Show(UIPanelType.GameHUDSPanel);

        SetState(GameState.Paused);

        StartCoroutine(StartCountdown());
    }

    public void RetryGame()
    {
        spawner.ResetSpawner();
        pot.ResetPot();
        ScoreManager.instance.ResetScore();

        StartGame();
    }

    public void GoToHome()
    {
        spawner.ResetSpawner();
        pot.ResetPot();

        ScoreManager.instance.ResetScore();

        SetState(GameState.MainMenu);

        MusicManager.Instance.PlayHomeMusic();
        UIManager.Instance.Show(UIPanelType.MainMenuPanel);
    }

    public void RegisterMiss()
    {
        if (CurrentState != GameState.Playing)
            return;

        currentMisses++;

        OnMissChanged?.Invoke(currentMisses);

        if (currentMisses >= maxMisses)
        {
            GameOver();
        }
    }

    public void OnPotionCollected(Potion potion)
    {
        if (CurrentState != GameState.Playing)
            return;

        switch (potion.potionType)
        {
            case PotionType.Potion1:
                ScoreManager.instance.AddScore(potion.score);
                SoundManager.Instance.PlaySound(SoundType.Potion1Collect);
                pot.greenExplosionEffect.Play();
                break;

            case PotionType.Potion2:
                ScoreManager.instance.AddScore(potion.score);
                SoundManager.Instance.PlaySound(SoundType.Potion2Collect);
                pot.blueExplosionEffect.Play();
                break;

            case PotionType.Poison:
                SoundManager.Instance.PlaySound(SoundType.PoisonExplosion);
                GameOverWithDelay(1f);
                break;
        }

        potion.ReturnToPool();
    }

    public int GetCurrentMisses()
    {
        return currentMisses;
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
    }
}
