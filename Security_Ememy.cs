using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Security_Ememy : MonoBehaviour
{
    [Header("ComponentField")]
    public Transform playerPosition;
    private Rigidbody2D securityEnemyRigid;
    private SpriteRenderer sprite;
    private Animator sercurityAnim;
    private TrailRenderer trailRenderer;

    [Header("MovementField")]
    [SerializeField] private float securitySpeed;

    [Header("ScriptField")]
    playerHealth playerHealths;

    [Header("ParticleField")]
    public ParticleSystem attackParticle;

    [Header("DashField")]
    private bool canDash;
    public float dashCoolDown;
    private float dashCounter;

    [Header("DirectionField")]
    private float distance;
    public float directionX;
    public float directionY;

    [Header("ColorField")]
    public Color color;

    [Header("CheckField")]
    private bool isPlayerDead = false;


    private void Awake()
    {
        // เข้าถึง Component ต่าง ๆ และ Subscript Event และ set ค่าต่าง ๆ เป็นค่าเริ่มต้น
        securityEnemyRigid = GetComponent<Rigidbody2D>();
        trailRenderer = GetComponent<TrailRenderer>();
        sprite = GetComponent<SpriteRenderer>();
        sercurityAnim = GetComponent<Animator>();
        playerHealths = GameObject.FindGameObjectWithTag("Player").GetComponent<playerHealth>();
        dashCounter = 0;
        playerHealth.isPlayerDiedMove += playerHaveDead;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isPlayerDead) // ถ้า player ไม่ตายจะทำงานดังนี้
        {
            distance = playerPosition.position.x - securityEnemyRigid.position.x; // Check ระยะห่างระหว่างยาม กับ ผู้เล่น

            if (!canDash)
            {
                // หมุนตัวละครตาม Player
                if (distance > 0)
                {
                    transform.localScale = new Vector3(2, 2, 2);
                }
                else if (distance < 0)
                {
                    transform.localScale = new Vector3(-2, 2, 2);
                }

                directionX = Mathf.Sign(playerPosition.position.x - transform.position.x); // หาทิศทางที่ Player อยู่ ทางซ้ายและขวา

                // หาทิศทางที่ Player อยู่ ทางบนและล่าง
                directionY = playerPosition.position.y - transform.position.y;
                if (directionY < -0.25f)
                {
                    directionY = -1;
                }
                else if (directionY > 0.25f)
                {
                    directionY = 1;
                }
                else
                {
                    directionY = 0;
                }

            }

            if (distance > 17) // ถ้าระยะห่างจากผู้เล่นเกิน 17 จะวาปไปข้างหลังผู้เล่น
            {
                transform.position = new Vector2((playerPosition.position.x - 7), (playerPosition.position.y + 3)); // ย้ายตำแหน่งไปข้างหลังผู้เล่น
                Invoke("playAttackParti", 0.1f); // ทำงานเล่น Effect
            }


            securityEnemyRigid.velocity = new Vector2(directionX, directionY) * securitySpeed; //เคลื่อนที่ไปยังทอศทางที่ Player อยู่
            dash(); // เรียกใช้งานฟั่งชั่น Dash

            sercurityAnim.SetBool("isDash", canDash); // Set Animation เป็นท่าพุ่ง
        }
        else // ทำงานเมื่อ Player ตาย
        {
            Invoke("playAttackParti", 0.1f); // ทำงานเล่น Effect
            securityEnemyRigid.velocity = new Vector2(0, 0); // ทำให้หยุดเคลื่อนไหว
            Invoke("DelayDestroy", 0.4f); // ทำลาย GameObject นี้ทิ้ง
        }

    }

    private void playerHaveDead() //แจ้งให้รู้ว่าผู้เล่นได้ตายแล้ว
    {
        isPlayerDead = true;
    }

    private void dash()
    {
        if (dashCounter >= 3.25f) // ก่อนจะ แดช จะแสดง Effect บอก
        {
            Invoke("playAttackParti", 0.1f); // ทำงานเล่น Effect
            StartCoroutine(flashing()); // ใช้งาน Coroutine Flashing 
        }
        
        // นับวลา Dash
        if (dashCounter >= dashCoolDown) 
        {
            canDash = true; // สั่งใช้งาน Dash

        }
        else
        {
            dashCounter += Time.deltaTime; // ถ้ายังไม่เริ่ม Dash ให่นับเวลาไปเรื่อย ๆ
        }
        if (canDash == true) // ใช้งาน Dash
        {
            // หาทิศทาง Dash แกน X
            if (transform.localScale.x == 2)
            {
                trailRenderer.emitting = true;
                dashCounter = 0;
                securityEnemyRigid.velocity = new Vector2(10, securityEnemyRigid.velocity.y); // พุ่งไปยังทิศทางที่กำหนด
                
            }
            else if (transform.localScale.x == -2)
            {
                trailRenderer.emitting = true;
                dashCounter = 0;
                securityEnemyRigid.velocity = new Vector2(-10, securityEnemyRigid.velocity.y); // พุ่งไปยังทิศทางที่กำหนด

            }

            // หาทิศทาง Dash แกน Y
            if (directionY > 0.5)
            {
                trailRenderer.emitting = true;
                dashCounter = 0;
                securityEnemyRigid.velocity = new Vector2(securityEnemyRigid.velocity.x, 10); // พุ่งไปยังทิศทางที่กำหนด
            }
            else if(directionY < -0.5f) 
            {
                trailRenderer.emitting = true;
                dashCounter = 0;
                securityEnemyRigid.velocity = new Vector2(securityEnemyRigid.velocity.x, -10); // พุ่งไปยังทิศทางที่กำหนด
            }

            else
            {
                trailRenderer.emitting = true;
                dashCounter = 0;
                securityEnemyRigid.velocity = new Vector2(securityEnemyRigid.velocity.x, 0); // พุ่งไปยังทิศทางที่กำหนด
            }

            StartCoroutine(dashCancel()); // ใช้งาน Coroutine dashCancel
        }
    } 

    private IEnumerator flashing()
    {
        securitySpeed = 0.5f; // ลดความเร็วยามลง
        sprite.color = Color.white; // เปลี่ยนสีตัวยาม
        yield return new WaitForSeconds(0.2f);
        sprite.color = color; // เปลี่ยนสีตัวยามกลัเป็นสีเดิม
        attackParticle.Stop(); // หยุด Effect
    }

    void playAttackParti()
    {
        attackParticle.Play(); // เล่น Effect
    }

    void DelayDestroy()
    {
        Destroy(gameObject); // ทำลาย GameObject นี้
    }

    private IEnumerator dashCancel() // reset ค่ากลับไปเป็นเหมือนเดิม
    {
        yield return new WaitForSeconds(0.5f);
        securitySpeed = 2;
        canDash = false;
        trailRenderer.emitting = false;
        securityEnemyRigid.velocity = new Vector2(directionX, directionY) * securitySpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) // ทำ Damage เมื่อชน Player
        {
            playerHealths.takeDamage(3);
        }
    }






}
