using UnityEngine;

public class AfterFinishTouched : MonoBehaviour {

    private FinishLine finishLineScript;
    private DumbellControls dumbellControlsScript;
    private void Start() {
        finishLineScript = FinishLine.Instance.GetComponent<FinishLine>();
        dumbellControlsScript = DumbellControls.Instance.GetComponent<DumbellControls>();

        finishLineScript.onDumbellReachedFinish += FinishLineScript_onDumbellReachedFinish;
    }

    private void FinishLineScript_onDumbellReachedFinish(object sender, System.EventArgs e) {
        dumbellControlsScript.FinishLineTouched();
    }
}