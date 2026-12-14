using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float fallMultiplier = 3f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private Transform footTransform;
    [SerializeField] private Vector2 size;
    [SerializeField] private LayerMask groundLayerMask;

    bool prevFlip;
    float xInput;
    float gravityScale = 2f;
    bool grounded;
    bool isAttacking;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //detecting inputs
        //movement
        xInput = Input.GetAxis("Horizontal");
        //jump
        if (Input.GetKeyDown(KeyCode.Space)&& grounded)
        {
            Debug.Log("jump pressed");
            Jump();
        }
        //attack
        if(Input.GetMouseButtonDown(0) && !isAttacking)
        {
            StartCoroutine(PerformAttack());
        }

        //store the last facing direction
        if (xInput!=0)
        {
            prevFlip = xInput < 0 ? true : false;
            spriteRenderer.flipX = prevFlip;
        }
       
        animator.SetBool("move", xInput != 0);
        animator.SetBool("jump", !grounded);

    }

    private void FixedUpdate()
    {
        //doing rb calculations
        rigidbody.position +=  new Vector2(xInput, 0) * Time.deltaTime * speed;

        //groundCheck
        var rayCastHit2D = Physics2D.BoxCast(footTransform.position, size, 0,Vector2.zero,0, groundLayerMask);
        if(rayCastHit2D)
        {
            grounded = true;
            
            Debug.Log("collided with : " + rayCastHit2D.collider.name);
        }
        else
        {
            grounded = false;

        }
        animator.SetFloat("velY", rigidbody.linearVelocityY);
        //fallMultiplier
        rigidbody.gravityScale = rigidbody.linearVelocityY < 0 ? 
                                 fallMultiplier : gravityScale;


        //
    }



    private void LateUpdate()
    {
        //updating camera /rendering 
    }
    IEnumerator PerformAttack()
    {
        isAttacking = true;
        animator.SetTrigger("attack");
        yield return new WaitForSeconds(0.6f);
        isAttacking = false;
        animator.ResetTrigger("attack");

    }
    private void Jump()
    {
        animator.SetBool("jump", true);
        rigidbody.linearVelocity = Vector2.up*jumpForce;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = grounded?Color.green:Color.red;
        Gizmos.DrawCube(footTransform.position, size);
    }

}
