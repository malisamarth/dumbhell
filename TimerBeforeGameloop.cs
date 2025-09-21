using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TimerBeforeGameloop : MonoBehaviour {

    public static TimerBeforeGameloop Instance { get; private set; }

    public event EventHandler timerBeforeGameloop;

    [SerializeField] private Image circleTimer;
    [SerializeField] private GameObject levelsMananger;
    [SerializeField] private GameObject timerObject;

    private DumbellControls dumbellControls;

    private float timer = 10f;
    private float maxTime = 10f;
    private float rateOfSpeed = 2f;

    private void Awake() {
        Instance = this;
    }
    private void Start() {
        dumbellControls = DumbellControls.Instance.GetComponent<DumbellControls>();
    }
    private void Update() {
        
        if (timer >= 0) {
            timer -= rateOfSpeed * Time.deltaTime;
            //.Log(timer);
            NormalizingAndFilling();
            dumbellControls.DeactiveControls();
        } else {
            ActiveGame();

        }

    }

    private void ActiveGame() {
        //levelsMananger.SetActive(true);
        timerObject.SetActive(false);
        timerBeforeGameloop?.Invoke(this, EventArgs.Empty);
        dumbellControls.ActiveControls();
    }

    private void NormalizingAndFilling () {
        circleTimer.fillAmount = timer / maxTime;
    }

}