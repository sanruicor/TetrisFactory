using UnityEngine;

public class SelectorHandler : MonoBehaviour
{
    private AudioSource audioSource;
    private Rigidbody rb;
    [SerializeField] private AudioClip releaseAudio;
    [SerializeField] private Transform[] snapPoints;
    [SerializeField] private TetrominoMachine tm;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        tm.SetTetrominoSelection(1);
    }

    public void OnHandlerReleased()
    {
        audioSource.PlayOneShot(releaseAudio);

        float minDistance = Vector3.Distance(transform.position, snapPoints[0].position);
        int nearestSnapPointIndex = 0;

        for (int i = 1; i < snapPoints.Length; i++)
        {
            if (Vector3.Distance(transform.position, snapPoints[i].position) < minDistance)
            {
                minDistance = Vector3.Distance(transform.position, snapPoints[i].position);
                nearestSnapPointIndex = i;
            }
        }

        transform.position = snapPoints[nearestSnapPointIndex].position;
        tm.SetTetrominoSelection(nearestSnapPointIndex);
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    public void OnHandlerGrabbed()
    {
        rb.constraints = RigidbodyConstraints.None;
    }
}
