using UnityEngine;

public class AbrirPuerta : MonoBehaviour
{
    public GameObject _doorObject; // Arrastra aquí el objeto "puerta" de tu edificio
    private bool _isOpened = false;

    void OnTriggerEnter(Collider other)
    {
        if (_isOpened) return;

        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null && GameManager.Instance._coinsCollected >= GameManager.Instance._coinsNeeded)
            {
                _isOpened = true;
                if (_doorObject != null)
                {
                    _doorObject.SetActive(false); // Abre/oculta la puerta
                }
                
                Debug.Log("¡Puerta abierta!");
            }
            else
            {
                Debug.Log("Te faltan monedas para activar el interruptor.");
            }
        }
    }
}