using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    private const float PREPARATION_TIME = 1.5f;

    [Inject] private SignalBus signalBus;
    [Inject] private LevelConfigSO levelConfig;

    [Header("Timer")]
    [SerializeField] private Timer timer = new();
    [SerializeField] private int currentLevelTime;

    [Header("Game Phase")]
    [SerializeField] private GamePhase gamePhase;
    [SerializeField] private bool isPaused;

    [Header("UI Displays")]
    [SerializeField] private GameStatusDisplay statusDisplay;
    [SerializeField] private TimerDisplay timerDisplay;
    [SerializeField] private GameCompletePanelDisplay completePanel;

    //Scene Service üzerinden scene fully loaded sinyalini dinleyip kamera blend hareketini ona göre yapabiliriz.

    public GamePhase GamePhase
    {
        get => gamePhase;
        set
        {
            if (gamePhase == value) return;
            gamePhase = value;
            SwitchGamePhase(value);
        }
    }

    private void Awake()
    {
        isPaused = false;
        Time.timeScale = 1;
    }

    //private void OnEnable()
    //{
    //    signalBus.Subscribe<SceneFullyLoadedSignal>(GameLoaded);
    //}

    //private void OnDisable()
    //{
    //    signalBus.Unsubscribe<SceneFullyLoadedSignal>(GameLoaded);
    //}

    //private void GameLoaded()
    //{
    //    GamePhase = GamePhase.Preparation;
    //}

    private void Start()
    {
        GamePhase = GamePhase.Preparation;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        switch (GamePhase)
        {
            case GamePhase.Preparation:
                Debug.Log(timer.Remaining);
                timer.Tick(deltaTime);
                if (timer.IsFinished)
                    GamePhase = levelConfig.StartPhase;
                break;

            case GamePhase.Countdown:

                timer.Tick(deltaTime);
                if (timer.IsFinished)
                    GamePhase = GamePhase.Play;
                break;

            case GamePhase.Play:

                timer.Tick(deltaTime);

                int remaningtime = Mathf.CeilToInt(timer.Remaining);
                if (remaningtime != currentLevelTime)
                {
                    currentLevelTime = remaningtime;
                    timerDisplay.UpdateTimerText(currentLevelTime);
                }

                if (timer.IsFinished)
                    GamePhase = GamePhase.Finish;
                break;
        }
    }

    private void SwitchGamePhase(GamePhase newPhase)
    {
        switch (newPhase)
        {
            case GamePhase.Preparation:
                statusDisplay.Hide();
                timer.Set(PREPARATION_TIME);
                break;

            //case GamePhase.Tutorial:

            //    break;

            case GamePhase.Countdown:
                timer.Set(levelConfig.CountdownTime);
                StartCoroutine(statusDisplay.ShowCountdown("Get Ready", "GO!", levelConfig.CountdownTime));
                break;

            case GamePhase.Play:
                statusDisplay.Hide();
                timer.Set(levelConfig.LevelTime);
                break;

            case GamePhase.Finish:
                statusDisplay.Show("Time's UP!");
                completePanel.ShowSetPanel();
                break;
        }

        signalBus.Fire(new GamePhaseChangedSignal(newPhase));
    }

    public void TooglePause()
    {
        //gamephase finish/prep durumunda izin vermeyebiliriz.
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
    }
}