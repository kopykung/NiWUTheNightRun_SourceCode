using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{

    public Transform startPoint;
    public Transform endPoint;
    public Transform playerPoint;
    public Slider progressSlider;

    public GameObject gameOverScreen;
    public GameObject endStageScreen;


    float timeScoreMax = 300;
    public float timeScoreNow;


    void Start()
    {
        // subscrite event และ เซ็ทค่าเป็นค่าเริ่มต้น

        MainMenu.isSceneLoad += loadScenReset;
        Time.timeScale = 1;
        timeScoreNow = timeScoreMax;
        playerHealth.callGameOver += gameOverScreenCall;
        progressSlider.minValue = startPoint.position.x;
        progressSlider.value = 0;
        progressSlider.maxValue = endPoint.position.x;
        gameOverScreen.SetActive(false);
        endStageScreen.SetActive(false);
    }

    public void resetGame() // loadscen ที่เล่นอยู่ใหม่ และ subscrite event
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // loadscen ที่เล่นอยู่ใหม่
        playerHealth.callGameOver -= gameOverScreenCall; //subscrite event ใหม่
    }

    void loadScenReset() 
    {
        playerHealth.callGameOver -= gameOverScreenCall; //subscrite event ใหม่
    }

    void gameOverScreenCall() 
    {
        gameOverScreen.SetActive(true); //เรียก UI gameover
        Invoke("delayTimeStop", 1.5f); //หยุดเกม หลังจาก 1.5วิ
    }

    void endStageScreenCall()
    {

        endStageScreen.SetActive(true); //เรียก UI จบด่าน
        Invoke("delayTimeStop", 0.75f); //หยุดเกม หลังจาก 1.5วิ


    }

    private void delayTimeStop() // คำสั่งหยุดเวลา
    {
        Time.timeScale = 0;
    }

    void Update()
    {
        // set ค่า slider
        progressSlider.value = playerPoint.position.x; // set ค่า slider ตามตำแหน่ง player
        progressSlider.maxValue = endPoint.position.x; // set ค่า slider จุดเริ้มจบ ตามตำแหน่งที่กำหนด
        progressSlider.minValue = startPoint.position.x; // set ค่า slider จุดเริ้มต้น ตามตำแหน่งที่กำหนด
        if (progressSlider.value == progressSlider.maxValue)
        {
            endStageScreenCall(); // เมื่อไปถึงจุดจบด่านเรียกใช้งาน UI จบด่าน
        }
        timeScoreNow -= Time.deltaTime; // นับค่าแต้มเวลา ให้ลดลงไปเรื่อย ๆ
    }
}
