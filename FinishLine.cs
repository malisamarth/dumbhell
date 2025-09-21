using System;
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public static FinishLine Instance { get; private set; }

    public event EventHandler onDumbellReachedFinish;

    public bool isDoubleFinished = false;
    private void Awake() {
        Instance = this;
    }
    private void OnTriggerEnter2D(Collider2D collision2D) {
        
        if (collision2D.gameObject.TryGetComponent(out DumbellControls dumbellControls)) {
            //Debug.Log("Dumbell Touched");
            onDumbellReachedFinish?.Invoke(this, EventArgs.Empty);
            isDoubleFinished = true;
        }

    }

}
