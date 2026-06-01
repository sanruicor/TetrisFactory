using UnityEngine;

public class ReadyButton : MonoBehaviour
{
    [SerializeField] private TetrominoMachine tm;
    [SerializeField] private GameObject redLed;
    [SerializeField] private GameObject greenLed;
    
    void Start()
    {
        redLed.SetActive(true);
        greenLed.SetActive(false);
    }

    void Update()
    {
        
    }

    public void OnButtonTouch()
    {
        tm.CheckMachineStatus();

        UpdateLed();
    }

    public void UpdateLed()
    {
        redLed.SetActive(!tm.IsReady);
        greenLed.SetActive(tm.IsReady);
    }
}
