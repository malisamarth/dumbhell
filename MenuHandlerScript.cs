using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuHandlerScript : MonoBehaviour {


    public void StartGame() {
        SceneManager.LoadScene(1);
    }

    public void HowToPlayScreen() {
        SceneManager.LoadScene(2);
    }

    public void RedirectToItchWebsite() {
        Application.OpenURL("https://debuggeddream.itch.io/");
    }

    public void RedirectToLinkIdnWebsite() {
        Application.OpenURL("https://www.linkedin.com/in/samarth-mali-bb8745343/");
    }

    public void RedirectToGithubRepo() {
        Application.OpenURL("https://github.com/malisamarth/dumbhell");
    }

    public void BackToMenu() {
        SceneManager.LoadScene(0);
    }
    public void CreditsScreenLoader() {
        SceneManager.LoadScene(3);
    }
    public void QuitGame() {
        Application.Quit();
    }

}
