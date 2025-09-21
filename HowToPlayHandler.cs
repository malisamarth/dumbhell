using UnityEngine;
using UnityEngine.SceneManagement;

public class HowToPlayHandler : MonoBehaviour {

    [SerializeField] private GameObject DumbbellInfo;
    [SerializeField] private GameObject FinishLineInfo;
    [SerializeField] private GameObject KeyControlInfo;
    [SerializeField] private GameObject WeightAndBreathInfo;

    private GameObject[] pageLoader = new GameObject[4];

    private int currentPage = 0;
    private int previousPage = 0;
    //private int draftCurrentPage = 0;
    void Start () { 

        pageLoader[0] = DumbbellInfo;
        pageLoader[1] = FinishLineInfo;
        pageLoader[2] = KeyControlInfo;
        pageLoader[3] = WeightAndBreathInfo;

        SetActiveScreen(currentPage);
    }

    public void NextPageLoadRequest() {
        SetActiveScreen(currentPage);
    }

    private void SetActiveScreen(int currentPageActive) {

        GameObject currentToActive = pageLoader[currentPageActive];

        currentToActive.SetActive(true);

        UpdateScreenNextValue();

    }

    private void UpdateScreenNextValue() {
        

        if (currentPage != 0) {
            PreviousPageDeactivator();
            Debug.Log("Dectivated");
        }

        currentPage++;
    }

    private void PreviousPageDeactivator() {

        previousPage = currentPage - 1;

        GameObject previousPageToDeactivate = pageLoader[previousPage];

        previousPageToDeactivate.SetActive(false);

    }

    public void PreviousPageAcivator() {

        Debug.Log(currentPage - 1);

        GameObject previousPageToDeactivate = pageLoader[currentPage - 1];

        

        previousPageToDeactivate.SetActive(false);

        currentPage = previousPage;

        SetActiveScreen(currentPage);

        Debug.Log("Previous Page");

    }

    public void MenuLoader() {
        SceneManager.LoadScene(0);
    }

}