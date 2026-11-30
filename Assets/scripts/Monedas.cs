using UnityEngine;

public class Monedas : MonoBehaviour
{
    public int _points = 10;
    public float _rotateSpeed = 90f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddCoin(_points);
            }
            Destroy(gameObject);
        }
    }
}