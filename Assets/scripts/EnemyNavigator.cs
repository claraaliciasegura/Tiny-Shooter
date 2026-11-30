using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyNavigator : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;       // Guardará el componente que mueve al enemigo por la malla azul
    private PlayerInputController _player;    // Guardará la referencia al script de tu jugador

    [Header("Configuración de Disparo")]
    public float _fireRate = 3f;              // Segundos que espera el enemigo entre disparo y disparo
    public GameObject _rocketPrefab;          // El Prefab del proyectil que va a disparar (rocketEnemy)
    public Transform _rocketSpawnPoint;       // El punto vacío delante del enemigo desde donde sale el proyectil (cañon)

    [Header("Vida y Barra de Vida")]
    public int _maxHP = 3;                    // Vida máxima del enemigo
    public int _currentHP;                    // Vida actual del enemigo
    public BarController _barController;      // Arrastra aquí el objeto "HealthBar" que tiene el script BarController

    void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _currentHP = _maxHP;
    }

    void Start()
    {
        _player = FindAnyObjectByType<PlayerInputController>();
        if (_player) _navMeshAgent.SetDestination(_player.transform.position);

        // Inicializamos la barra de vida a través de BarController
        if (_barController != null)
        {
            _barController.SetMaxHealth(_maxHP);
        }

        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        if (_player != null)
        {
            _navMeshAgent.SetDestination(_player.transform.position);
            // Miramos al jugador manteniendo la Y del enemigo para que no se incline
            this.transform.LookAt(new Vector3(_player.transform.position.x, this.transform.position.y, _player.transform.position.z));
        }
    }

    // Corutina que permite pausar el disparo sin congelar el movimiento del enemigo
    IEnumerator FireRoutine()
    {
        while (_player != null)
        {
            yield return new WaitForSeconds(_fireRate);

            if (_rocketPrefab != null && _rocketSpawnPoint != null && _player != null)
            {
                RocketMover newProjectile = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, this.transform.rotation).GetComponent<RocketMover>();
                // Apunta hacia el jugador manteniendo la altura del cañón para que no caiga en picado al suelo
                newProjectile.transform.LookAt(new Vector3(_player.transform.position.x, _rocketSpawnPoint.position.y, _player.transform.position.z));
            }
        }
    }

    // Método al que llamará el proyectil cuando impacte contra este enemigo
    public void TakeDamage(int damage)
    {
        _currentHP -= damage;

        // Actualizamos la barra de vida visualmente a través de BarController
        if (_barController != null)
        {
            _barController.SetHealth(_currentHP);
        }

        // Si el enemigo se queda sin vida, sumamos 50 pts y destruimos al enemigo
        if (_currentHP <= 0)
        {
            if (GameManager.Instance != null) GameManager.Instance.AddScore(50);  
            Destroy(this.gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }
}