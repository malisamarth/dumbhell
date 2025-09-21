using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using static DumbellControls;

public class LevelsManager : MonoBehaviour {

    public static LevelsManager Instance { get; private set; }

    public event EventHandler tryAgainActivated;
    public event EventHandler gameHasStarted;
    public event EventHandler winGameEvent;
    public event EventHandler loseScreenActivated;

    private Rigidbody2D dumbellControlsRigidbody2D;
    private DumbellControls DumbellControlsScript;
    private FinishLine finishLineScript;
    private BaseGround baseGroundScript;
    private TimerBeforeGameloop timerBeforeGameloop;
    private GameLoopSoundManager gameLoopSoundManager; 

    public event EventHandler<WeightGeneratedEventArgs> WeightGenerated;
        public class WeightGeneratedEventArgs : EventArgs {
            public int weightGeneratedValue;
        };

    [SerializeField] private TextMeshProUGUI weightage;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI actionText;

    [SerializeField] private GameObject winScreenObject;
    [SerializeField] private GameObject loseScreenObject;

    private int randomWeightage = 0;
    private int score = 0;
    private const int WIN_SCORE = 100;
    private bool levelActive = true;
    private bool actionGoTextActive = false;
    private int levelWeightage = 0;
    private bool isBeforeTimerDone = false;
    private bool isLoseScreenActivated = false;

    private void Awake() {
        Instance = this;
    }
    private void Start() {
        finishLineScript = FinishLine.Instance.GetComponent<FinishLine>();
        DumbellControlsScript = DumbellControls.Instance.GetComponent<DumbellControls>();
        dumbellControlsRigidbody2D = DumbellControls.Instance.GetComponent<Rigidbody2D>();
        baseGroundScript = BaseGround.Instance.GetComponent<BaseGround>();
        timerBeforeGameloop = TimerBeforeGameloop.Instance.GetComponent<TimerBeforeGameloop>();
        gameLoopSoundManager = GameLoopSoundManager.Instance.GetComponent<GameLoopSoundManager>();

        finishLineScript.onDumbellReachedFinish += FinishLineScript_onDumbellReachedFinish;
        DumbellControlsScript.dumbleIsInAir += DumbellControlsScript_dumbleIsInAir;
        timerBeforeGameloop.timerBeforeGameloop += TimerBeforeGameloop_timerBeforeGameloop;
        baseGroundScript.OnFailedScreen += BaseGroundScript_onFailedScreen;

        newLevel();
    }

    private void TimerBeforeGameloop_timerBeforeGameloop(object sender, EventArgs e) {
        isBeforeTimerDone = true;
    }

    private void Update() {
        
        if (!levelActive && score <= WIN_SCORE) {
            levelActive = true;
            PauseBeforeNextLevel();
        } else if (score == WIN_SCORE) {
            gameLoopSoundManager.PlayWinAudio();
            winGameEvent?.Invoke(this, EventArgs.Empty); ///
            DumbellControlsScript.PlayerWon();
            winScreenObject.SetActive(true);
            DumbellControlsScript.DeactiveControls();
            if (Input.GetKeyDown(KeyCode.Return)) {
                NewGame();
            }

        }


        if (!finishLineScript.isDoubleFinished) {
            if (Input.GetKeyDown(KeyCode.Return)) {
                TryAgain();
            }
        }

    }

    private void BaseGroundScript_onFailedScreen(object sender, System.EventArgs e) {
        if (!finishLineScript.isDoubleFinished) {
            LoseScreenLoader();
            if (isLoseScreenActivated) {
                gameLoopSoundManager.GroundFailTouchSound();
                isLoseScreenActivated = false;
            }
            
            
        }
    }

    public void LoseScreenLoader() {
        loseScreenActivated?.Invoke(this, EventArgs.Empty);
        isLoseScreenActivated = true;
        gameLoopSoundManager.PlayLoseAudio();
        loseScreenObject.SetActive(true);
        DumbellControlsScript.DeactiveControls();
        Debug.Log("lOSEsCREENlOADERs");
    }
    public void TryAgain() {
        gameLoopSoundManager.SetLoseAudioActive();
        tryAgainActivated?.Invoke(this, EventArgs.Empty);
        NewGame();
        loseScreenObject.SetActive(false);
    }
    public void NewGame() {
        isLoseScreenActivated = true;
        gameLoopSoundManager.SetWinAudioActive();
        gameHasStarted?.Invoke(this, EventArgs.Empty);
        winScreenObject.SetActive(false);
        levelWeightage = 0;
        newLevel();
        DumbellControlsScript.NewGameStarted();
        score = 0;
        scoreText.text = "Score - 00";
    }

    private void newLevel() {
        
        levelWeightage++;
        //Debug.Log(levelWeightage);
        ActionGoText();
        DumbellControlsScript.ActiveControls();
        actionGoTextActive = false;
        finishLineScript.isDoubleFinished = false;
        RandomWeightage();
        //dumbellControlsRigidbody2D.position = new Vector2(0.31f, -3.43f);
        DumbellControlsScript.NextLevelTouched();
        //levelActive = true;
    }
    private void FinishLineScript_onDumbellReachedFinish(object sender, System.EventArgs e) {
        gameLoopSoundManager.FinishLineTouchedAudio();
        DumbellControlsScript.DeactiveControls();
        ActionComplimentText();
        AddScore();
        levelActive = false;
    }

    /*private void RandomWeightage() {
        randomWeightage = UnityEngine.Random.Range(1, 11);
        WeightGenerated?.Invoke(this, new WeightGeneratedEventArgs {
            weightGeneratedValue = randomWeightage,
        });

        dumbellControlsRigidbody2D.gravityScale = randomWeightage ;
        weightage.text = (randomWeightage * 10).ToString() + " Kg";
    }*/

    private void RandomWeightage() {

        randomWeightage = levelWeightage;

        WeightGenerated?.Invoke(this, new WeightGeneratedEventArgs {
            weightGeneratedValue = randomWeightage,
        });

        dumbellControlsRigidbody2D.gravityScale = randomWeightage;
        weightage.text = (randomWeightage * 10).ToString() + " Kg";
    }

    private void AddScore() {
        score += 10;
        scoreText.text = "Score - " + score.ToString();
    }

    private void DumbellControlsScript_dumbleIsInAir(object sender, System.EventArgs e) {
        if (actionGoTextActive == false) {
            actionText.gameObject.SetActive(false);
        }
    }

    private void ActionGoText() {
        if (isBeforeTimerDone) {
            actionText.gameObject.SetActive(true);
            actionText.text = "Go!!";
            actionGoTextActive = true;
        }
    }

    private void ActionComplimentText() {
        actionText.text = "Woahh!!";
        actionText.gameObject.SetActive(true);
    }

    public void BackToMenu() {
        SceneManager.LoadScene(0);
    }

    public void PauseBeforeNextLevel() {
        StartCoroutine(WaitAndSwitch());
    }

    private System.Collections.IEnumerator WaitAndSwitch() {
        yield return new WaitForSeconds(2f);  // Wait 1 second
        newLevel();
    }


}

