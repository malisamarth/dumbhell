using System;
using UnityEngine;

public class BaseGround : MonoBehaviour {

    public static BaseGround Instance { get; private set; }

    public event EventHandler OnFailedScreen;

    private DumbellControls dumbellControls;

    private void Awake() {
        Instance = this;
    }
    private void Start() {
        dumbellControls = DumbellControls.Instance.GetComponent<DumbellControls>();
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.TryGetComponent(out DumbellControls dumbellControls) && dumbellControls.wasDumbleInAir) {
            OnFailedScreen?.Invoke(this, new EventArgs());
            Debug.Log("fail fail fail fail");
            //dumbellControls.DeactiveControls();
        }    
    }

}