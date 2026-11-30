using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Necesario para modificar el texto TextMeshPro

public class LevelController : MonoBehaviour
{
    [Header("Configuración de Meta")]
    public string _nextSceneName = "Nivel2";
    public bool _isFinalLevel = false;
    public GameObject _victoryPanel;
    public TextMeshProUGUI _victoryText; // Arrastra aquí el texto que está dentro de VictoryPanel

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!_isFinalLevel)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SaveProgressForNextLevel();
                }
                SceneManager.LoadScene(_nextSceneName);
            }
            else
            {
                if (_victoryPanel != null)
                {
                    _victoryPanel.SetActive(true);
                }

                // Escribimos la puntuación acumulada en el texto final
                if (_victoryText != null && GameManager.Instance != null)
                {
                    _victoryText.text = "¡Enhorabuena! Has completado el juego\n\nPuntuación final: " + GameManager.Instance._score;
                }

                Time.timeScale = 0f;
            }
        }
    }
}