using System;
using UnityEngine;

public class TetrominoMachine : MonoBehaviour
{
    private int tetrominoSelectedIndex;
    private AudioSource audioSource;
    [SerializeField] private AudioClip checkAudio;
    [SerializeField] private AudioClip tetrominoExpulsion;

    [SerializeField] private GameObject[] tetrominoPrefabs;
    [SerializeField] private TetrominoSocket[] sockets;
    [SerializeField] private Transform SpawnPoint; 
    [SerializeField] private ReadyButton readyButton;
    private bool isReady;
    public bool IsReady => isReady;
    
    void Start()
    {
        isReady = false;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        
    }

    public void SetTetrominoSelection(int tetrominoSelectedIndex)
    {
        this.tetrominoSelectedIndex = tetrominoSelectedIndex;
        CheckMachineStatus();
    }

    internal void CheckMachineStatus()
    {
        isReady = true;

        audioSource.PlayOneShot(checkAudio);

        foreach (TetrominoSocket ts in sockets)
        {
            if (ts.GetCube() == null)
            {
                isReady = false;
                return;
            }
        }

        foreach (TetrominoSocket ts in sockets)
        {
            if (ts.GetCube().GetComponent<CubePainter>().PaintID != tetrominoSelectedIndex)
            {
                isReady = false;
                return;
            }
        }
    }

    public void Operate()
    {
        if (isReady)
        {
            GameObject tetromino = Instantiate(tetrominoPrefabs[tetrominoSelectedIndex], SpawnPoint.position, SpawnPoint.rotation);
            tetromino.GetComponent<Rigidbody>().AddForce(transform.right * 10f, ForceMode.Impulse);
            audioSource.PlayOneShot(tetrominoExpulsion);

            foreach (TetrominoSocket ts in sockets)
            {
                Destroy(ts.GetCube());
            }
        }

        isReady = false;
        readyButton.UpdateLed();
    }
}
