using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    //[SerializeField] private float speed;
    private Rigidbody _rb;
    private float _inputX;
    private float _inputY;

    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float maxSpeed;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        _inputX = Input.GetAxisRaw("Horizontal");
        _inputY = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(_inputX, 0, _inputY);
        movement.Normalize();

        var targetSpeed = movement * maxSpeed;
        var currentVelocity = _rb.linearVelocity;
        var currentYVelocity = _rb.linearVelocity.y;
        var hasInput = movement.sqrMagnitude > 0.1f;
        var maxStep = (hasInput ? acceleration : deceleration) * Time.deltaTime;
        currentVelocity = Vector3.MoveTowards(currentVelocity, targetSpeed, maxStep);
        currentVelocity.y = currentYVelocity;
        _rb.linearVelocity = currentVelocity;
    }
}