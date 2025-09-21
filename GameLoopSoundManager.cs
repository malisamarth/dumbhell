using UnityEngine;

public class GameLoopSoundManager : MonoBehaviour {

    public static GameLoopSoundManager Instance { private set; get; }

    private DumbellControls dumbellControls;
    private LevelsManager levelsManager;

    [SerializeField] private AudioClip loseAudio;
    [SerializeField] private AudioClip winAudio;
    [SerializeField] private AudioClip finishLineTouched;
    [SerializeField] private AudioClip groundFailTouchSound;
    [SerializeField] private AudioClip dumbbellLiftSound;
    [SerializeField] private AudioClip breathingSound;


    private bool isLoseActive = false;
    private bool isWinActive = false;
    private bool isLoseScreenActivated = false;
    private bool playedOnce = true;


    private void Awake() {
        Instance = this;
    }

    private void Start() {
        dumbellControls = DumbellControls.Instance.GetComponent<DumbellControls>();
        levelsManager = LevelsManager.Instance.GetComponent<LevelsManager>();
        dumbellControls.dumbleIsPressed += DumbellControls_dumbleIsPressed;
        levelsManager.loseScreenActivated += LevelsManager_loseScreenActivated;
        levelsManager.tryAgainActivated += LevelsManager_tryAgainActivated;
    }

    private void LevelsManager_tryAgainActivated(object sender, System.EventArgs e) {
        isLoseScreenActivated = false;
        playedOnce = true;
    }

    private void LevelsManager_loseScreenActivated(object sender, System.EventArgs e) {
        isLoseScreenActivated = true;
    }

    private void DumbellControls_dumbleIsPressed(object sender, System.EventArgs e) {
        DumbbellLiftSound();
    }
    public void BreathingSoundEffect() {
        if (!isLoseScreenActivated) {
            AudioSource.PlayClipAtPoint(breathingSound, Camera.main.transform.position);
        }
        
    }
    public void DumbbellLiftSound() {
        if (!isLoseScreenActivated) {
            AudioSource.PlayClipAtPoint(dumbbellLiftSound, Camera.main.transform.position);
        }
        
    }
    public void FinishLineTouchedAudio() {
        if (!isLoseScreenActivated) {
            AudioSource.PlayClipAtPoint(finishLineTouched, Camera.main.transform.position);
        }
        
    }
    public void GroundFailTouchSound() {
        if (!isLoseScreenActivated || playedOnce) {
            AudioSource.PlayClipAtPoint(groundFailTouchSound, Camera.main.transform.position);
            playedOnce = false;
        }
        
    }
    public void PlayLoseAudio() {
        if (!isLoseActive) {
            AudioSource.PlayClipAtPoint(loseAudio, Camera.main.transform.position);
            isLoseActive = true;
        }
        
    }
    public void PlayWinAudio() {
        if (!isWinActive) {
            AudioSource.PlayClipAtPoint(winAudio, Camera.main.transform.position);
            isWinActive = true;
        }

    }
    public void SetLoseAudioActive() {
        isLoseActive = false;
    }

    public void SetWinAudioActive() {
        isWinActive = false;
    }

}