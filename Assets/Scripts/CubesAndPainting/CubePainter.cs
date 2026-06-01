using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubePainter : MonoBehaviour
{
    private bool painted = false;
    public bool IsPainted => painted;
    
    private int paintID = -1;
    public int PaintID => paintID;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    public void SetMaterial(Material m, int paintID) {
        if(! painted) {
            GetComponent<MeshRenderer>().material = m;
            this.paintID = paintID;
            painted = true;
        }
    }

}
