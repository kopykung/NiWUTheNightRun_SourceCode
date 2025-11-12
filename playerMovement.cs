using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class playerMovement : MonoBehaviour
{
    [Header("ComponentField")]
    private Rigidbody2D playerRigid;
    private Collider2D playerColli;
    private Animator playerAnim;
    private TrailRenderer dashLine;

    [Header("CheckField")]
    public Transform wallCheck;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Transform EndPoint;

    [Header("MovementField")]
    private float playerSpeed = 8.0f;
    private float Horizontalinput;
    private float Verticalinput;

    [Header("LogicCheckField")]
    private bool grounded;
    private bool isWalled;
    private bool isWallSlided;
    private bool isHit = false;
    private bool isDead = false;

    [Header("SoundField")]
    public AudioSource jumpSound;
    public AudioSource winSound;
    public AudioSource dashSound;

    private void Awake()
    {
        // เข้าถึง Component ต่าง ๆ และ Subscript Event
        playerColli = GetComponent<Collider2D>();
        playerRigid = GetComponent<Rigidbody2D>(); 
        playerAnim = GetComponent<Animator>();
        dashLine = GetComponent<TrailRenderer>();
        playerHealth.isPlayerDiedMove += disableMovement;
    }

    void Update()
    {
        if (!isDead) // ทำงาน เมื่อผู้เล่นยังไม่ตาย
        {

            if (transform.position.x < EndPoint.position.x) // ทำงานเมื่อยังไม่ถึงเส้นชัย
            {
                // รับค่า Input แนวตั้งเก็บใ Verticalinput
                Verticalinput = Input.GetAxis("Vertical");
                // รับค่า Input แนวนอนเก็บใน Horizontalinput
                Horizontalinput = Input.GetAxis("Horizontal");

                // เคลื่อนที่ Player ตาม ค่าInput ที่ได้รับ
                playerRigid.velocity = new Vector2(Horizontalinput * playerSpeed, playerRigid.velocity.y);

                // เมื่อตัวละครหันซ้ายขวาให้หันตัวละครตามด้านนั้น ๆ
                if (isDashed == false)
                {
                    if (canWallJump == false) // ถ้า walljump อยู่จะหันหน้าไม่ได้
                    {
                        flip(); // ใช้ method flib หรืแการหันหน้้า
                    }
                    wallSlide(); // ใช้ method wallSlide
                    wallJump(); // ใช้ method wallJump
                    jump(); // ใช้ method jump หรือก็คือกระโดด  
                }

                if (isHit == true) // เมื่อโดนตี เรียกใช้ Coroutine getHitBounce
                {
                    StartCoroutine(getHitBounce());
                }
                
                dash(); // ใช้ method dash หรือก็คือพุ่ง
            }
            else // ทำงานเมื่อถึงเส้นชัย
            {
                playerRigid.velocity = new Vector2(0,0); // ให้ตัวละครไม่เคลื่อนที่
            }
            
        }
        else // ทำงานเมื่อผู้เล่นตาย
        {
            grounded = true; 
            playerRigid.velocity = new Vector2(0, 3); // ขยับให้ผู้เล่นลอยขึ้น
            playerAnim.SetTrigger("isDead"); // เล่นอนิเมชั่นตาย
        }
       
        // เซ็ทค่า boolean ใน animator เพื่อเปลี่ยนท่าทางผู้เล่นตามเงื่อนไข
        playerAnim.SetBool("isRun", Horizontalinput != 0);
        playerAnim.SetBool("grounded", grounded);

        // เช็คว่าผู้เล่นอยู่บนพื้นไหม
        grounded = Physics2D.OverlapBox(groundCheck.position, new Vector2(0.31f, 0.15f), 0, groundLayer);

        // เช็คว่าผู้เล่นชนกำแพงไหม
        isWalled = Physics2D.OverlapBox(wallCheck.position, new Vector2(0.3f, 0.85f), 0, groundLayer);
    }

    
    
    void disableMovement() // ปิดการเคลื่อนที่ โดยการบอกว่าผู้เล่นตาย
    {
        isDead = true;
    }

    #region flip
    private void flip()
    {
        if (Horizontalinput > 0.01f) // เดินไปทางขวาให้หันตัวละครทางขวา
        {
            transform.localScale = new Vector3(2, 2, 2);
            
        }
        else if (Horizontalinput < -0.01f) // เดินไปทางซ้ายให้หันตัวละครทางซ้าย
        {
            transform.localScale = new Vector3(-2, 2, 2);
            
        }
    }
    #endregion

    #region wallJump and wallSlid
    [Header("wallJumpField")]
    [SerializeField] private bool canWallJump;
    [SerializeField] private float wallJumpDuration = 0.3f;
    [SerializeField] private float wallForceX;
    [SerializeField] private float wallForceY;

    private void wallJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isWallSlided == true) // ถ้า wall slide และกด space bar จะทำการกระโดยไปข้างหลัง
        {
            
            canWallJump = true;
            Invoke("stopWallJump", wallJumpDuration); // set ค่า ความเร่งกลับมาเป็นเหมือนเดิม ตามระยะเวลาที่ set ไว้
        }

        if (canWallJump == true)
        {
            playerRigid.velocity = new Vector2(wallForceX * -Horizontalinput, wallForceY); //ทำการกระโดยไปข้างหลัง

        }
    }

    private void stopWallJump() // set ค่า ความเร่งกลับมาเป็นเหมือนเดิม
    {
        canWallJump = false;
    }

    [Header("wallSlidField")]
    private float wallSildSpeed = 1f;
    private void wallSlide()
    {
        if (isWalled && !grounded && Horizontalinput != 0) // ถ้าไม่ได้อบู่บนพื้น และเคลื่อนที่อยู่ และชนกำแพงอยู่ จะค่อย ๆ ไหลลงไป ทำการ wallSlide และเล่น Effect
        {
 
            playerRigid.velocity = new Vector2(playerRigid.velocity.x, Mathf.Clamp(playerRigid.velocity.y, -wallSildSpeed, float.MaxValue)); // ตัวละครค่อย ๆ ไหลลงไป
            isWallSlided = true; // แจ้งเตือนว่าทำการ wallslide แล้ว
            Invoke("playWallParticle", 0.1f); // เล่น Effect

        }
        else
        {
            stopWallParticle();
            isWallSlided = false;
        }
    }
    #endregion

    #region jump
    
    [Header("jumpField")]
    [SerializeField] private float jumpPower = 8f;
    private float coyoteTimeCounter;
    [SerializeField] private float coyoteTime;
    private float jumpBufferCounter;
    [SerializeField] private float jumpBufferTime;

    // คำสั่งกระโดด
    private void jump()
    {
        
        if (Input.GetKeyDown(KeyCode.Space)) // เมื่อกดกระโดยจะเริ่ม Countdown เวลา เพื่อกันผู้เล่นที่เผลอกดกระโดยก่อนที่จะถึงพื้นเล็กน้อยให้ยังสามารถกระโดดได้อยู่เมื่อตัวแตะพื้น
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }


        if (grounded == true) // reset ค่ากระโดด และ ค่า dash
        {
            canDash = true; // reset ค่า dash
            coyoteTimeCounter = coyoteTime; // reset ค่ากระโดด 
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime; // นับถอยหลังเพื่อกันผู้เล่นที่กดกระโดดหลังออกจากพื้นเพียงเสี้ยววิให้ยังกระโดดได้
        }

        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            jumpSound.Play(); // เล่นเสียงกระโดด
            playerRigid.velocity = new Vector2(playerRigid.velocity.x, jumpPower); // กระโดด
            jumpBufferCounter = 0; // set ค่าเพื่อกันการโดดหลายที
            if (grounded == true)
            {
                walkParti.Play(); // เล่นเ effect
            }
        }
        if (Input.GetKeyUp(KeyCode.Space) && playerRigid.velocity.y > 0) // ถ้าปล่อยปุ่มกระโดดก่อนที่ จะถึงจุดสูงสุดที่จะกระโดดได้ก็จะตัดการกระโดดไป
        {
            
            playerRigid.velocity = new Vector2(playerRigid.velocity.x, playerRigid.velocity.y * 0.5f); // กระโดด
            coyoteTimeCounter = 0; // set ค่าเพื่อกันการโดดหลายที
        }
    }
    #endregion

    #region Dash
    [Header("dashField")]
    [SerializeField] private float dashPower;
    [SerializeField] private float dashTime;
    private Vector2 dashDirection;
    private bool isDashed;
    private bool canDash;

    private void dash()
    {

        if (canDash == true && Input.GetKeyDown(KeyCode.LeftShift)) // เมื่อกด ศำดะ ฆ้รดะ และยังสามารถ dash ได้ resrt dash เมื่ออยู่บนพื้น
        {
            isDashed = true;
            canDash = false;
            dashLine.emitting = true;
            dashSound.Play(); // เล่นเสียง dash
            
            // check ทิศทางในการ dash
            if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                dashDirection = new Vector2(-1, dashDirection.y );
            }
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                dashDirection = new Vector2(1, dashDirection.y);
            }
            else
            {
                dashDirection = new Vector2(0, dashDirection.y);
            }
            
            if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                dashDirection = new Vector2(dashDirection.x , 1);
            }
            else if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                dashDirection = new Vector2(dashDirection.x, -1);
            }
            else
            {
                dashDirection = new Vector2(dashDirection.x, 0);
            }
            
            if (dashDirection == Vector2.zero)
            {
                dashDirection = new Vector2(transform.localScale.x, 0);
            }
            StartCoroutine(stopDash());
        }
        if (isDashed == true)
        {
            playerRigid.velocity = dashDirection.normalized * dashPower; // dash ไปยังทิศทางที่กด
            return;
        }
    }

    private IEnumerator stopDash() // reset ค่าต่าง ๆ ให้กลับมาเหมือนเดิม
    {
        yield return new WaitForSeconds(dashTime);
        dashLine.emitting = false;
        isDashed = false;
        canDash = false;
        playerRigid.velocity = new Vector2(playerRigid.velocity.x, 0);
    }
    #endregion

    #region Particle

    [Header("ParticleField")]
    public ParticleSystem walkParti;
    public ParticleSystem wallParti;

    private void playParticle() // เล่น Effect
    {
        if (grounded)
        {
            walkParti.Play();
        }
    }

    private void stopWallParticle() // หยุดเล่น Effect
    {
        wallParti.Stop();
    }
    
    private void playWallParticle() // เล่น Effect
    {
        wallParti.Play();
    }
    #endregion


    // เช็คการชน
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            isHit = true; // เมื่อโดนตัว Enemy ให้แจ้งว่าโดนตี เพื่อให้ผู้เล่นกระเด็นถอยหลัง
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            Invoke("playParticle", 0.1f); // เมื่อกระโดดลงพื้นให้เล่น Effect
        }
        

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
        {
            winSound.Play(); // เมื่อถึงเส้นชัยให้เล่นเพลง
        }
    
    }

    private IEnumerator getHitBounce() // ให้ผู้เล่นกระเด็นไปข้างหลัง
    {

        playerRigid.velocity = new Vector2(transform.localScale.x * -4, 5);
        yield return new WaitForSeconds(0.1f);
        isHit = false;
        playerRigid.velocity = new Vector2(playerRigid.velocity.x, playerRigid.velocity.y);
    }
}