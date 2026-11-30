using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configuración del Portal")]
    public GameObject _enemyPrefab;      // Arrastra aquí el Prefab de "enemigo" desde tu carpeta Prefabs
    public Transform _spawnPoint;        // Punto exacto donde aparece el enemigo (puede ser el mismo portal)
    public float _spawnInterval = 5f;    // Cada cuántos segundos sale un enemigo
    public int _maxEnemies = 5;          // Límite de enemigos activos a la vez para no saturar el nivel

    void Start()
    {
        if (_spawnPoint == null) _spawnPoint = this.transform;
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnInterval);

            // Contamos cuántos enemigos hay vivos en la escena
            int currentEnemies = FindObjectsByType<EnemyNavigator>().Length;

            if (_enemyPrefab != null && currentEnemies < _maxEnemies)
            {
                Instantiate(_enemyPrefab, _spawnPoint.position, _spawnPoint.rotation);
            }
        }
    }
}