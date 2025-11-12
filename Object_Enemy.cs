using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Object_Enemy : MonoBehaviour
{
    playerHealth playerHealths;
    int damage = 1;
    Transform playerPosition;
    public SpriteRenderer enemySprite;
    bool playerInRange;
    bool canDetech;
    public ParticleSystem attackParticle;
    private Rigidbody2D enemyRG;
    [SerializeField] float speedAttack;
    TrailRenderer TrailRenderer;
    public Vector2 direction;

    private void Awake()
    {
        // เข้าถึง Component ต่าง ๆ และ set ค่าต่าง ๆ เป็นค่าเริ่มต้น
        playerPosition = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        enemyRG = GetComponent<Rigidbody2D>();
        TrailRenderer = GetComponent<TrailRenderer>();
        playerHealths = GameObject.FindGameObjectWithTag("Player").GetComponent<playerHealth>();
        canDetech = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && canDetech == true) // เมื่อผู้เล่นเข้าสู่ระยะ Collision ที่ isTriggrer ไว้
        {
            playerInRange = true; // แจ้งเตือนว่าผู้เล่นเข้าสู่ระยะแล้ว
            StartCoroutine(attack()); // ทำการพุ่งไปยัง Player
            canDetech = false; // มีไว้เพื่อให้ ทำการโจมตีเพียงครั้งเดียว
        }
    }

    private void Update()
    {
        if (playerInRange) // เมื่อผู้เล่นเข้าสู่ระยะแล้ว
        {
            enemySprite.color = Color.Lerp(enemySprite.color, Color.magenta, 2 * Time.deltaTime); // เปลี่ยนเป็นสีชมพู
            transform.Translate(Vector3.up * 8 * Time.deltaTime);  // ค่อย ๆ ลอยขึ้นไป
        }
    }

    private IEnumerator attack()
    {
        yield return new WaitForSeconds(0.5f);
        playerInRange = false; // หยุดการลอยและการเปลี่ยนสี
        TrailRenderer.emitting = true;
        direction = playerPosition.position - transform.position; // หาทิศทางที่ผู้เล่ยอยู่
        enemyRG.velocity = new Vector2(direction.x, direction.y).normalized * speedAttack; // พุ่งไปยังทิศที่ผู้เล่ยอยู่
        float rotation = Mathf.Atan2(-direction.y, direction.x) * Mathf.Rad2Deg; // หามุมหมุนที่ต้องการให้หันหน้าไปยังผู้เล่ย
        transform.rotation = Quaternion.Euler(0, 0, rotation); // หันหน้าไปยังผู้เล่ย
    }





    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) // ทำดาเมจเมื่อชนผู้เล่น
        {
            playerHealths.takeDamage(damage);
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Ground") && canDetech == false) // หัลงจากโจมตีไปแล้วถ้าชนพื้นจะทำลาย GameObject นี้
        {
            Destroy(gameObject);
        }
    }
}
