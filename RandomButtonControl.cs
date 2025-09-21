using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class RandomButtonControl : MonoBehaviour {

    public static RandomButtonControl Instance { get; private set; }

    private void Awake() {
        Instance = this;
    }
    private void Update() {
        
    }

    public KeyCode GetRandomKeyCode() {
        return RandomButtonControll();
    }

    private KeyCode RandomButtonControll() {

        int randomButtonNumber = Random.Range(1, 6);
        KeyCode generatedkeyCode;

        switch (randomButtonNumber) {
            case 1:
                generatedkeyCode = KeyCode.UpArrow;
                break;
            case 2:
                generatedkeyCode = KeyCode.DownArrow;
                break;
            case 3:
                generatedkeyCode = KeyCode.LeftArrow;
                break;
            case 4:
                generatedkeyCode = KeyCode.RightArrow;
                break;
            case 5:
                generatedkeyCode = KeyCode.Space;
                break;
            default:
                generatedkeyCode = KeyCode.Space;
                break;
        }

        return generatedkeyCode;

    }

}


