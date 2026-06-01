using UnityEngine;

public class OperationLever : MonoBehaviour
{
    [SerializeField] private TetrominoMachine tm;
    private Quaternion startRotation;
    private Rigidbody rb;

    
    void Start()
    {
        startRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (transform.eulerAngles.x < 330 && transform.eulerAngles.x > 180)
        {
            tm.Operate();
        }
    }

    public void OnLeverReleased()
    {
        transform.rotation = startRotation;
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    public void OnLeverGrabbed()
    {
        rb.constraints = RigidbodyConstraints.None;
    }
}
