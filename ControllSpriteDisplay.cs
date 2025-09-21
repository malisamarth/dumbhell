using UnityEngine;

public class ControllSpriteDisplay : MonoBehaviour {

    [SerializeField] private GameObject upArrowKey;
    [SerializeField] private GameObject downArrowKey;
    [SerializeField] private GameObject leftArrowKey;
    [SerializeField] private GameObject rightArrowKey;
    [SerializeField] private GameObject spaceKey;

    private DumbellControls dumbellControls;

    private void Awake() {
        SetActiveControllSprite(false, false, false, false, false);
        dumbellControls = DumbellControls.Instance.GetComponent<DumbellControls>();
        dumbellControls.RandomKeyGenerated += DumbellControls_randomKeyGenerated;
    }


    private void DumbellControls_randomKeyGenerated(object sender, DumbellControls.randomKeyGeneratedEventArgs e) {

        KeyCode generatedKeyCode = e.generatedKeyCode;

        ActivatingSprites(generatedKeyCode);

        //Debug.Log("Listened");
    }

    private void ActivatingSprites (KeyCode generatedKeyCode) {
        switch (generatedKeyCode) {

            case KeyCode.UpArrow:
                SetActiveControllSprite(true, false, false, false, false);
                //Debug.Log("UpArrow activated");
                break;
            case KeyCode.DownArrow:
                SetActiveControllSprite(false, true, false, false, false);
                //Debug.Log("DownArrow activated");
                break;
            case KeyCode.RightArrow:
                SetActiveControllSprite(false, false, false, true, false);
                //Debug.Log("RightArrow activated");
                break;
            case KeyCode.LeftArrow:
                SetActiveControllSprite(false, false, true, false, false);
                //Debug.Log("LeftArrow activated");
                break;
            case KeyCode.Space:
                SetActiveControllSprite(false, false, false, false, true);
                //Debug.Log("Space activated");
                break;
            default:
                SetActiveControllSprite(false, false, false, false, true);
                //Debug.Log("default space activated");
                break;
        }
    }
    private void SetActiveControllSprite(bool upArrowKeyBool, bool downArrowKeyBool, bool leftArrowKeyBool, bool rightArrowKeyBool, bool spaceKeyBool) {
        upArrowKey.SetActive(upArrowKeyBool);
        downArrowKey.SetActive(downArrowKeyBool);
        leftArrowKey.SetActive(leftArrowKeyBool);
        rightArrowKey.SetActive(rightArrowKeyBool);
        spaceKey.SetActive(spaceKeyBool);
    }

}
