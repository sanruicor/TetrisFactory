using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SportBillyBag : MonoBehaviour
{
    private List<GameObject> objects;
    [SerializeField] private InputActionReference releaseActionReference;
    [SerializeField] private TextMeshProUGUI display1;
    [SerializeField] private TextMeshProUGUI display2;


    void Start()
    {
        objects = new List<GameObject>();

        releaseActionReference.action.performed += ReleaseObject;
    } 
    
    private void ReleaseObject(InputAction.CallbackContext context)
    {
        if (objects.Count >= 1)
        {
            objects[0].SetActive(true);
            objects[0].transform.parent = null;
            objects.RemoveAt(0);
        }
        UpdateUI();
    }

    void OnCollisionEnter(Collision other)
    {
        Debug.Log("[SportBillyBag] OnCollisionEnter");

        if (other.collider.GetComponent<SportBillyObject>())
        {
            other.collider.gameObject.SetActive(false);
            objects.Add(other.collider.gameObject);

            // No estrictamente necesario
            other.collider.transform.parent = transform;
            other.collider.transform.position = transform.position + transform.forward * 0.3f;
            other.collider.transform.rotation = transform.rotation;
        }
        UpdateUI();
    }

    private void UpdateUI()
    {
        display1.text = objects.Count.ToString();
        display2.text = objects.Count.ToString();
    }
}
