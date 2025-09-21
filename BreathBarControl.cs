using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class BreathBarControl : MonoBehaviour {

    [SerializeField] private Image breathBar;

    private LevelsManager levelsManager;
    private BaseGround baseGroundScript;
    private TimerBeforeGameloop timerBeforeGameloopScript;
    private GameLoopSoundManager gameLoopSoundManager;

    private float drainRate = 1f;
    private float maxBreathValue = 10;
    private float hardLevelBreathValue = 7.370f;
    private int miniBreathValue = 0;
    private float newBreathAddValue = 3f;
    private float failedBreathValue = 2.71f;
    private float currentBreathValue;
    private bool isLevelStarted = false;
    private bool beforeTimerRunning = false;
    private bool tryAgainActivated = false;
    private bool hasGameWon = false;
    private void Awake() {
        currentBreathValue = 6.23f;
        BreathBarCurrentValue();
    }

    private void Start() {
        levelsManager = LevelsManager.Instance.GetComponent<LevelsManager>();
        baseGroundScript = BaseGround.Instance.GetComponent<BaseGround>();
        timerBeforeGameloopScript = TimerBeforeGameloop.Instance.GetComponent<TimerBeforeGameloop>();
        gameLoopSoundManager = GameLoopSoundManager.Instance.GetComponent<GameLoopSoundManager>();


        levelsManager.tryAgainActivated += LevelsManager_tryAgainActivated;
        baseGroundScript.OnFailedScreen += BaseGroundScript_onFailedScreen;
        timerBeforeGameloopScript.timerBeforeGameloop += TimerBeforeGameloopScript_timerBeforeGameloop;
        levelsManager.gameHasStarted += LevelsManager_gameHasStarted;
        levelsManager.winGameEvent += LevelsManager_winGameEvent;
    }

    private void LevelsManager_winGameEvent(object sender, System.EventArgs e) {
        hasGameWon = true;
    }

    private void Update() {

        if (currentBreathValue >= failedBreathValue && isLevelStarted && !tryAgainActivated && !hasGameWon) {
            if (currentBreathValue > miniBreathValue && currentBreathValue < hardLevelBreathValue) {
                
                currentBreathValue -= drainRate * Time.deltaTime;
                currentBreathValue = Mathf.Max(0, currentBreathValue);
                BreathBarCurrentValue();
                //Debug.Log(currentBreathValue);
            } else {
                LoseScreenLoaderBreath();
            }

            if (Input.GetKeyDown(KeyCode.B)) {
                gameLoopSoundManager.BreathingSoundEffect();
                if (currentBreathValue <= maxBreathValue) {
                    currentBreathValue += (drainRate / newBreathAddValue);
                    BreathBarCurrentValue();
                }
            }

        } else if (tryAgainActivated) {

            //LoseScreenLoaderBreath();

        } else if (beforeTimerRunning && !hasGameWon) {
            LoseScreenLoaderBreath();
            BreathBarLoseColorChanger();
        }

        setColor(GetBreathValueNormalizer());

        //Debug.Log(currentBreathValue);
    }

    private void setColor(float currentNormalizedBreathValue) {

        if (GetBreathValueNormalizer() < 0.394f) {
            BreathBarMidColorChanger();
        } else if (GetBreathValueNormalizer() > 0.6340443f) {
            BreathBarLoseColorChanger();
        } else {
            breathBar.color = new Color(0.2372f, 0.4212f, 0.8113f, 1f);
        }

    }

    private void LevelsManager_gameHasStarted(object sender, System.EventArgs e) {
        tryAgainActivated = false;
        hasGameWon = false;
    }

    private void TimerBeforeGameloopScript_timerBeforeGameloop(object sender, System.EventArgs e) {
        isLevelStarted = true;
        beforeTimerRunning = true;
    }

    private void BaseGroundScript_onFailedScreen(object sender, System.EventArgs e) {
        isLevelStarted = false;
        tryAgainActivated = true;
    }

    private void LevelsManager_tryAgainActivated(object sender, System.EventArgs e) {
        isLevelStarted = true;
        currentBreathValue = 6.23f;
        GetBreathValueNormalizer();
    }

    private void LoseScreenLoaderBreath() {
        levelsManager.LoseScreenLoader();

    }
    private void BreathBarCurrentValue() {
        breathBar.fillAmount = GetBreathValueNormalizer();
    }

    private void BreathBarLoseColorChanger() {
        breathBar.color = Color.red;
    }

    private void BreathBarMidColorChanger() {
        breathBar.color = Color.yellow;
    }

    private float GetBreathValueNormalizer() {
        return currentBreathValue / maxBreathValue;
    }
}
