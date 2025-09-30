using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_movement : MonoBehaviour
{
	[Header("移動")]
	[SerializeField] private float moveSpeed = 8f;
	[SerializeField] private float acceleration = 20f;
	[SerializeField] private float deceleration = 25f;
	
	[Header("跳躍")]
	[SerializeField] private float jumpHeight = 4f;
	[SerializeField] private float timeToApex = 0.5f;
	[SerializeField] private float maxJumps = 2;
	
	[Header("跳躍緩衝 & 邊緣跳躍")]
	[SerializeField] private float coyoteTime = 0.1f;
	[SerializeField] private float jumpBufferTime = 0.1f;
	
	[Header("地面檢查")]
	[SerializeField] private Transform groundCheck;
	[SerializeField] private float groundCheckRadius = 0.2f;
	[SerializeField] private LayerMask groundLayer;
	
	private Rigidbody2D rb;//鋼體
	private bool isGrounded;
	private int jumpCount;//跳躍次數判定，預設0
	
	private float moveInput; //移動
	
	//調整水平移動加減速度
	private	float targetSpeed; 
	private float currentSpeed;
	
	private float gravity;//重力
	private float jumpVelocity;//跳躍速度
	
	private bool facingRight;//面相
	
	//計時器
	private float coyoteTimer;//邊緣跳
	private float jumpBufferTimer;//跳躍緩衝
	
    // Start is called before the first frame update
    void Start()
    {
	    rb = GetComponent<Rigidbody2D>();//抓鋼體
	    
	    //物理計算 重力跟出速度
	    gravity = (2 * jumpHeight) / (timeToApex * timeToApex);
	    jumpVelocity = gravity * timeToApex;
	    
	    rb.gravityScale = gravity / Physics2D.gravity.magnitude;
    }

    // Update is called once per frame
    void Update()
    {
	    isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
	    
	    if(isGrounded)
	    {
	    	jumpCount = 0;
	    	coyoteTimer	=coyoteTime;
	    }
	    else
	    {
	    	coyoteTimer -= coyoteTime; 
	    }
	    
	    moveInput = Input.GetAxisRaw	("Horizontal");
	    
	    if(Input.GetButtonDown("Jump"))
	    {
	    	jumpBufferTimer = jumpBufferTime;
	    }
	    else
	    {
	    	jumpBufferTimer -= jumpBufferTime;
	    }
	    
	    if (jumpBufferTimer > 0 && (coyoteTimer > 0 || jumpCount < maxJumps - 1))
	    {
		    rb.velocity = new Vector2(rb.velocity.x, jumpVelocity);
		    jumpCount++;
		    jumpBufferTimer = 0; // 用掉後清空
	    }

	    // 可變跳躍：放開按鍵 → 減少上升速度
	    if (Input.GetButtonUp("Jump") && rb.velocity.y > 0)
	    {
		    rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
	    }

	    // 翻轉角色朝向
	    if (moveInput > 0 && !facingRight) Flip();
	    else if (moveInput < 0 && facingRight) Flip();
    }
    
	void FixedUpdate()
	{
		targetSpeed = moveInput * moveSpeed;
		float accel = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
		currentSpeed = Mathf.MoveTowards(rb.velocity.x, targetSpeed, accel * Time.fixedDeltaTime);
		rb.velocity = new Vector2(currentSpeed, rb.velocity.y);
		Debug.Log($"MoveInput={moveInput}, Velocity={rb.velocity}");
	}
	
	private void Flip()
	{
		facingRight = !facingRight;
		Vector3 scale = transform.localScale;
		scale.x *= -1;
		transform.localScale = scale;
	}
}
