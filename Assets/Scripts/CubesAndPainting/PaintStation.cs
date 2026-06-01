using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintStation : MonoBehaviour
{
    public Material paintMaterial;
    public int paintID;
    public MeshRenderer paintIndicator;
    // Start is called before the first frame update
    void Start()
    {
        paintIndicator.material = paintMaterial;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        
        if(other.CompareTag("CubeModule")) {
            other.GetComponent<CubePainter>().SetMaterial(paintMaterial, paintID);
            Debug.Log("[PaintStation] " + other.gameObject.tag);
        }

    }
} 
