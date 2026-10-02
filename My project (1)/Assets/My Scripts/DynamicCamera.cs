using UnityEngine;

public class DynamicCamera : MonoBehaviour
{
    [SerializeField] private GameObject topDownCamera;

    private void OnTriggerEnter(Collider other)
    {
        switch (other.CompareTag("Player"))
        {
            case true: topDownCamera.SetActive(true);
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        switch(other.CompareTag("Player"))
        {
            case true: topDownCamera.SetActive(false);
                break;
        }
    }
}