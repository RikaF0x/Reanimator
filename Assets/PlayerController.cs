using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    private Rigidbody2D _rb;
    private Animator _myanimator;
    private float _horizontalInput;
    private SpriteRenderer _myRenderer;
    private static readonly int _speed = Animator.StringToHash("Speed");
    private static readonly int _attack = Animator.StringToHash("Attack");
    private static readonly int _jump = Animator.StringToHash("Jump");
    private bool inAir = false;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _myanimator = GetComponent<Animator>();
        _myRenderer = _myanimator.GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _horizontalInput = Input.GetAxisRaw("Horizontal");
        
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Attack();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!inAir)
            {
                Jump();
            }
        }
        
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        _rb.linearVelocityX = speed * _horizontalInput;
        if (_horizontalInput > 0)
        {
            _myRenderer.flipX = false;
        } 
        else if (_horizontalInput < 0)
        {
            _myRenderer.flipX = true;
        }
        _myanimator.SetFloat(_speed, Mathf.Abs(_horizontalInput));
    }

    private void Attack()
    {
        _myanimator.SetTrigger(_attack);
    }

    private void Jump()
    {
        _rb.AddForce(Vector2.up * speed, ForceMode2D.Impulse);
        inAir = true;
        _myanimator.SetBool(_jump, inAir);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            inAir = false;
            _myanimator.SetBool(_jump, inAir);
        }
    }
}
