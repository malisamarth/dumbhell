using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class DumbellControls : MonoBehaviour {

    public static DumbellControls Instance { get; private set; }

    public event EventHandler<randomKeyGeneratedEventArgs> RandomKeyGenerated;
    public class randomKeyGeneratedEventArgs : EventArgs {
        public KeyCode generatedKeyCode;
    }

    public event EventHandler dumbleIsInAir;
    public event EventHandler dumbleIsPressed;

    private FinishLine finishLine;
    private Rigidbody2D dumbellRigidbody2D;
    private RandomButtonControl randomButtonControl;
    private LevelsManager levelsManager;
    private BaseGround baseGround;

    private bool isFinishedLineTouched = false;
    private bool isPlayerWon = false;
    public bool wasDumbleInAir = false;
    private bool isSuccedorFailedControl = true;
    private bool isRandomGenratedKeyCode = false;

    private bool forceControlStop = false; //This was added to stop 'controlling' of dumbell. I couldn't find where error is, so this is force stop!!

    private KeyCode genratedKeyCode;

    private int weightageGenerated;

    private void Awake() {
        Instance = this;
        dumbellRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Start() {
        forceControlStop = true;
        finishLine = FinishLine.Instance.GetComponent<FinishLine>();
        randomButtonControl = RandomButtonControl.Instance.GetComponent<RandomButtonControl>();
        levelsManager = LevelsManager.Instance.GetComponent<LevelsManager>();
        baseGround = BaseGround.Instance.GetComponent<BaseGround>();

        levelsManager.WeightGenerated += LevelsManager_weightGenerated;
        finishLine.onDumbellReachedFinish += FinishLine_onDumbellReachedFinish;
        baseGround.OnFailedScreen += BaseGround_OnFailedScreen;

        isRandomGenratedKeyCode = true;
        GetRandomKeyCode();
        
    }

    private void BaseGround_OnFailedScreen(object sender, EventArgs e) {
        ForceStopControl();
    }

    private void ForceStopControl() {
        forceControlStop = false;
    }

    private void ForceStartControl() {
        forceControlStop = true;
    }

    private void FinishLine_onDumbellReachedFinish(object sender, EventArgs e) {
        wasDumbleInAir = false;
    }

    private void Update() {
        if (Input.GetKeyDown(genratedKeyCode) && !isFinishedLineTouched && !isPlayerWon && isSuccedorFailedControl && isRandomGenratedKeyCode && forceControlStop) {
            Controll();
            dumbleIsPressed?.Invoke(this, EventArgs.Empty);
        } else {
            Debug.Log("Control = " + isSuccedorFailedControl);
        }
            
    }

    private void LevelsManager_weightGenerated(object sender, LevelsManager.WeightGeneratedEventArgs e) {
        weightageGenerated = e.weightGeneratedValue;
    }
    private void Controll() {

        if ( weightageGenerated >= 8 && weightageGenerated <= 10 ) {
            ControllRigidbody(25f); ;
        }else if (weightageGenerated >= 5 && weightageGenerated <= 8) {
            ControllRigidbody(20f);
        } else if (weightageGenerated >= 3 && weightageGenerated <= 5) {
            ControllRigidbody(15f);
        } else if (weightageGenerated >= 1 && weightageGenerated <= 3) {
            ControllRigidbody(8f);
        }
    }

    private void ControllRigidbody(float paraLinearVelocityY) {
        dumbellRigidbody2D.linearVelocityY = paraLinearVelocityY;
        wasDumbleInAir = true;
        dumbleIsInAir?.Invoke(this, EventArgs.Empty);
        isRandomGenratedKeyCode = false;
        GetRandomKeyCode();
    }

    private void GetRandomKeyCode() {
        genratedKeyCode = randomButtonControl.GetRandomKeyCode();

        RandomKeyGenerated?.Invoke(this, new randomKeyGeneratedEventArgs {
            generatedKeyCode = genratedKeyCode,
        });

        isRandomGenratedKeyCode = true;
        //Debug.Log(genratedKeyCode);
    }

    public void ActiveControls() {
        isSuccedorFailedControl = true;
        ForceStartControl();
    }

    public void DeactiveControls() {
        isSuccedorFailedControl = false;
        Debug.Log("Deactive Control");
    }
    public void FinishLineTouched() {
        isFinishedLineTouched = true;
    }

    public void NextLevelTouched() {
        isFinishedLineTouched = false;
    }

    public void PlayerWon() {
        isPlayerWon = true;
    }

    public void NewGameStarted() {
        isPlayerWon = false;
    }

}
