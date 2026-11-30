using UnityEngine;

public class RocketMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    public float _speed = 25f;
    public int _damage = 1;
    public string _targetTag;   // Pon "Enemy" en el proyectil del jugador y "Player" en el del enemigo
    public float _lifeTime = 3f; // Se destruye solo tras 3 segundos (punto extra)

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _rigidbody.linearVelocity = transform.forward * _speed;
        Destroy(this.gameObject, _lifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignora otros triggers (como monedas o zonas de meta)
        if (other.isTrigger) return;

        if (other.CompareTag(_targetTag))
        {
            // Llama a TakeDamage tanto si es PlayerInputController como EnemyNavigator
            other.SendMessageUpwards("TakeDamage", _damage, SendMessageOptions.DontRequireReceiver);
            Destroy(this.gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            // Se destruye al chocar contra suelo, paredes o plataformas
            Destroy(this.gameObject);
        }
    }
}