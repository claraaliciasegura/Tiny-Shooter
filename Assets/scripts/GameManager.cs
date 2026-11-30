using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Puntuación y Progreso")]
    public int _score = 0;
    public int _savedScore = 0;          // Guarda los puntos con los que empezaste el nivel actual
    public int _coinsCollected = 0;
    public int _coinsNeeded = 5;

    [Header("Interfaz (UI)")]
    public TextMeshProUGUI _scoreText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Se ejecuta automáticamente cada vez que carga o se reinicia cualquier nivel
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 1. Si no tiene referencia al texto tras recargar, busca el objeto por nombre o tag
        if (_scoreText == null)
        {
            GameObject textObj = GameObject.Find("ScoreText"); // Asegúrate de llamar "ScoreText" a tu objeto de texto en el Canvas
            if (textObj != null)
            {
                _scoreText = textObj.GetComponent<TextMeshProUGUI>();
            }
        }

        // 2. Actualiza el texto inmediatamente para que nunca se quede en "New text"
        ActualizarUI();
    }

    void Start()
    {
        ActualizarUI();
    }

    // Llama a este método desde PlayerHealth cuando mueras por caída o sin vida
    public void ResetLevelProgress()
    {
        _score = _savedScore;
        _coinsCollected = 0;
        ActualizarUI();
    }

    // Llama a este método desde LevelGoal al pasar al Nivel 2 para guardar los puntos acumulados
    public void SaveProgressForNextLevel()
    {
        _savedScore = _score;
        _coinsCollected = 0;
    }

    public void AddScore(int points)
    {
        _score += points;
        ActualizarUI();
    }

    public void AddCoin(int points)
    {
        _coinsCollected++;
        _score += points;
        ActualizarUI();
    }

    public void ActualizarUI()
    {
        if (_scoreText != null)
        {
            _scoreText.text = "Puntos: " + _score + " | Monedas: " + _coinsCollected + "/" + _coinsNeeded;
        }
    }
}