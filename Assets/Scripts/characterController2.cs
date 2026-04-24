using UnityEngine;

public class characterController2: MonoBehaviour
{
    public float jumpForce = 20.0f;
    public float speed = 1.0f;
    private float moveDirection;
    private bool jump;
    private bool grounded = true;
    private bool moving;
    private Rigidbody2D _rigidbody2d;
    private SpriteRenderer _spriteRenderer;
    private Animator anim;

   void Awake()
    {
        anim = GetComponent<Animator>(); //Caching Animator
    }

    void Start()
    {
        _rigidbody2d = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
       
        _rigidbody2d.velocity = new Vector2(speed * moveDirection, _rigidbody2d.velocity.y);

        if(jump && grounded)
        {
            _rigidbody2d.velocity = new Vector2(_rigidbody2d.velocity.x, jumpForce);
            jump = false;
            grounded = false;
        }
    }

    void Update()
    {

        if(grounded == true && ((Input.GetKey(KeyCode.A)) || (Input.GetKey(KeyCode.D) )))
        {
            if (Input.GetKey(KeyCode.A))
            {
                moveDirection = -1.0f;
                _spriteRenderer.flipX = true;
                anim.SetFloat("speed", speed);
            }

            else if(Input.GetKey(KeyCode.D))
            {
                moveDirection = 1.0f;
                _spriteRenderer.flipX = false;
                anim.SetFloat("speed", speed);
            }

            else 
            {
                moveDirection = 0.0f;
                anim.SetFloat("speed", 0.0f);
            }

            if (grounded == true && Input.GetKey(KeyCode.Space))
            {
                jump = true;
                grounded = false;
                anim.SetTrigger("jump");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Ground")
        {
            anim.SetBool("grounded", true);
            grounded = true;
        }
    }
}
