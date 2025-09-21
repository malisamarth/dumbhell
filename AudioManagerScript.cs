using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManagerScript : MonoBehaviour {



    [SerializeField] private AudioClip backgroundMusic;

    private AudioSource audioSource;

    private static AudioManagerScript instance; // Singleton reference

    private void Awake() {


        // ✅ Singleton pattern: Only one AudioManager exists
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        // Run for first scene
        SceneTransitionBackgroundMusic(SceneManager.GetActiveScene());

        // Subscribe to scene changes so it updates automatically
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    private void OnDestroy() {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    private void OnSceneChanged(Scene oldScene, Scene newScene) {
        SceneTransitionBackgroundMusic(newScene);
    }

    private void SceneTransitionBackgroundMusic(Scene currentScene) {
        if (currentScene.buildIndex == 0) {
            SetVolume(1f);
            PlayMusic();
        } else if (currentScene.buildIndex == 1) {
            SetVolume(0.1f); // muted
            PlayMusic();
        } else if (currentScene.buildIndex == 2 || currentScene.buildIndex == 3) {
            SetVolume(0.5f);
            PlayMusic();
        }
    }

    public void PlayMusic() {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    public void StopMusic() {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }

    public void SetVolume(float volume) {
        audioSource.volume = Mathf.Clamp01(volume);
    }

}
