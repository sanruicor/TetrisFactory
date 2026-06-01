using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TetrominoSocket : MonoBehaviour {
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;

    public GameObject redLed;
    public GameObject greenLed;

    // Start is called before the first frame update
    void Start()
    {
        RedLight();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject GetCube() {
        if(socket.interactablesSelected.Count == 0) {
            return null;
        }
        return ((UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable)socket.interactablesSelected[0]).gameObject;
    }

    public void ObjectSelected() {
        GameObject cube = GetCube();
        if(cube.GetComponent<CubePainter>().IsPainted) {
           GreenLight();
        } else {
           RedLight();
        }
    }


    public void ObjectReleased() {
        RedLight();
    }

    private void RedLight() {
        redLed.SetActive(true);
        greenLed.SetActive(false);       
    }

    private void GreenLight() {
        redLed.SetActive(false);
        greenLed.SetActive(true);        
    }
}
