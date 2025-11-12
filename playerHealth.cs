using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class playerHealth : MonoBehaviour
{
    private SpriteRenderer playerSprite;
    [SerializeField]private int healthMax;
    public int healthCurrent;
    private float invincibleDuration;
    private bool canTakeDamage = true;
    public ParticleSystem bloodEffect;
    public UIHeart UIHeart;
    public GameObject screenHeal;
    public GameObject screenDamage;
    private bool isTakeDamage;
    private bool isHeal;
    public AudioSource getDamageSound;
    public AudioSource deadSound;


    public static event Action callGameOver;
    public static event Action isPlayerDiedMove;

    void Awake()
    {
        // set ค่าเริ่มต้น
        healthCurrent = healthMax;
        playerSprite = GetComponent<SpriteRenderer>();
        UIHeart.setMaxHeart(healthMax);
    }

    public void takeDamage(int damage) // ทำดาเมจแก่ผู้เล่ย ลดเลือด
    { 
        if(healthCurrent > 0)  // ถ้่เลือดมากกว่า 0 จะทำงาน
        {
            getDamageSound.Play(); // เล่นเสียงเจ็บ
            healthCurrent -= damage; // ลดเลือด
            StartCoroutine(flashRed()); // เปลี่ยนตัวเป็นสีแดง
            screenDamage.SetActive(true);// เปิดจอแดง
            isTakeDamage = true;// แจ้งว่าโดนดาเมจ
            
            StartCoroutine(disableScreenChage()); // ปิดจอแดง

            if (healthCurrent <= 0) // ถ้าเลือดเหลือ 0 
            {
                getDamageSound.Stop(); // หยุดเสียงเจ็บ
                Debug.Log("You Die");
                Invoke("gameOverScreen", 1f); // เรียกหน้าจบเกม
                healthCurrent = 0; // เซ็ทเลือดเป็น 0
                deadSound.Play(); // เล่นเสียงตาย
                if (isPlayerDiedMove != null)
                {
                    isPlayerDiedMove.Invoke(); // หยุดการเคลื่อนไหว
                }
            }
        }
        UIHeart.updateHearts(healthCurrent); // แสดงผล UI

    }

    public void healHealth(int healAmount) // เพิ่มเลือด
    {
        screenHeal.SetActive(true); // เปิดจอเขียว
        healthCurrent += healAmount; // เพิ่มเลือด
        isHeal = true; // แจ้งว่าโดนฮีล
        StartCoroutine(disableScreenChage()); // ปิดจอเขียว
        if (healthCurrent >= 3) // ถ้าเลือดเกิน 3 ให้เซ้ทกลับมา 3 เหมือนเดิม
        {
            healthCurrent = healthMax;
        }
        UIHeart.updateHearts(healthCurrent); // แสดงผล UI
    }

    private IEnumerator disableScreenChage() // ปิดการเปลี่ยนสีจอ
    {
        yield return new WaitForSeconds(0.5f);
        if (isTakeDamage)
        {
            screenDamage.SetActive(false);
            isTakeDamage = false;
        }
        else if (isHeal)
        {
            screenHeal.SetActive(false);
            isHeal = false;
        }
    }

    private void gameOverScreen() // เรียก Ui gameover
    {
        callGameOver.Invoke();
    }

    private IEnumerator flashRed() // เปลี่ยนตัวผู้เล่นเป็นสีแดง
    {
        playerSprite.color = Color.red;
        bloodEffect.Play();
        yield return new WaitForSeconds(0.2f);
        playerSprite.color = Color.white;
    }

}


