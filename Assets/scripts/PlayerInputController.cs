using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [Header("Movimiento y Salto")]
    [SerializeField]
    float speed, ThrustForce;
    Vector2 move;
    float directionX, directionZ;
    bool jump, isGrounded;
    Rigidbody rb;

    [Header("Disparo y Ratón")]
    [SerializeField] GameObject _rocketPrefab;      // Arrastra aquí RocketPlayer
    [SerializeField] Transform fireStartPos;        // Arrastra aquí "cañon" (hijo de player)
    [SerializeField] LayerMask _clickableLayers;    // Selecciona "Ground"
    [SerializeField] float _fireCooldown = 0.25f;
    private float _nextFireTime;
    private bool _isAttack;
    private Vector2 mousePos;
    private RaycastHit _hitMouse;
    private Vector3 _lookAtPos;

    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
    }

    void Update()
    {
        if (jump && isGrounded)
        {
            Jump();
        }

        Move();

        // Actualizar apuntado continuamente y rotar al jugador hacia el cursor
        UpdateMousePosInWorld();
        if (_lookAtPos != Vector3.zero)
        {
            transform.LookAt(_lookAtPos);
        }

        if (_isAttack && Time.time >= _nextFireTime)
        {
            Fire();
            _nextFireTime = Time.time + _fireCooldown;
        }
    }

    private void Move()
    {
        directionX = move.x;
        directionZ = move.y;

        transform.Translate(directionX * speed * Time.deltaTime, 0, directionZ * Time.deltaTime * speed, Space.World);
    }

    public void OnMove(InputValue value) => move = value.Get<Vector2>();

    private void Jump()
    {
        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        jump = false;
        isGrounded = false;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed) jump = true;
    }

    public void OnAttack(InputValue value) => _isAttack = value.isPressed;

    public void OnMouseMove(InputValue value)
    {
        mousePos = value.Get<Vector2>();
        UpdateMousePosInWorld();
    }

    private void UpdateMousePosInWorld()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        if (Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers))
        {
            _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z);
        }
    }

    private void Fire()
    {
        UpdateMousePosInWorld();

        if (_rocketPrefab != null && fireStartPos != null)
        {
            RocketMover newProjectile = Instantiate(_rocketPrefab, fireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();
            newProjectile.transform.LookAt(_lookAtPos);
        }
    }

    private void OnCollisionStay(Collision collision) => isGrounded = true;
    private void OnCollisionExit(Collision collision) => isGrounded = false;
}