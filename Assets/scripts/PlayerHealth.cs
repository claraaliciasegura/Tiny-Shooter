using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public int _maxHP = 3;
    public int _currentHP;
    public GameObject[] _hearts; // Arrastra aquí Life, Life (1) y Life (2) de CanvasVidas

    void Start()
    {
        _currentHP = _maxHP;
        ActualizarCorazones();
    }

    void Update()
    {
        // Si cae por un precipicio, reinicia el nivel
        if (transform.position.y < -10f)
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetLevelProgress();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Método público al que llamará RocketMover.cs cuando te dé un proyectil enemigo
    public void TakeDamage(int damage)
    {
        _currentHP -= damage;
        ActualizarCorazones();

        if (_currentHP <= 0)
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetLevelProgress();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void ActualizarCorazones()
    {
        if (_hearts == null) return;
        for (int i = 0; i < _hearts.Length; i++)
        {
            if (_hearts[i] != null)
            {
                _hearts[i].SetActive(i < _currentHP);
            }
        }
    }
}