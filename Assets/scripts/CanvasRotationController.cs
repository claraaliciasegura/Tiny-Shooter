using UnityEngine;

public class CanvasRotationController : MonoBehaviour
{
    void Update()
    {
            transform.rotation = Camera.main.transform.rotation;
    }
}