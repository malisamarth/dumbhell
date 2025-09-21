using UnityEngine;

public class WeightageBackgroundColor : MonoBehaviour {

    [SerializeField] private GameObject redBg;
    [SerializeField] private GameObject yellowBg;
    [SerializeField] private GameObject greenBg;

    private LevelsManager levelsManager;
    private void Awake () {
        levelsManager = LevelsManager.Instance.GetComponent<LevelsManager>();
        levelsManager.WeightGenerated += LevelsManager_weightGenerated;
    }

    private void LevelsManager_weightGenerated(object sender, LevelsManager.WeightGeneratedEventArgs e) {

        int weightGeneratedValue = e.weightGeneratedValue;

        SetWeightColor(weightGeneratedValue);

    }

    private void SetWeightColor(int weightGeneratedValue) {
        if (weightGeneratedValue >= 1 && weightGeneratedValue <= 4) {
            SetActiveWeightBg(false, false, true);
        } else if (weightGeneratedValue >= 5 && weightGeneratedValue <= 7) {
            SetActiveWeightBg(false, true, false);
        } else if (weightGeneratedValue >= 8 && weightGeneratedValue <= 10) {
            SetActiveWeightBg(true, false, false);
        }
    }
    private void SetActiveWeightBg(bool redBgBool, bool yellowBgBool, bool greenBgBool) {
        redBg.SetActive(redBgBool);
        yellowBg.SetActive(yellowBgBool);
        greenBg.SetActive(greenBgBool);
    }
}
