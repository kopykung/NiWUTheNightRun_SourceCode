using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paralax_BackGround : MonoBehaviour
{

    private float length, startPosition;
    [SerializeField] private float paralaxFactor;
    public GameObject cam;
    [SerializeField] private bool isThisOneObject;
    

    void Start()
    {
        // เข้าถึง Component ต่าง ๆ และ set ค่าต่าง ๆ เป็นค่าเริ่มต้น
        startPosition = transform.position.x; // start position เก็บค่าเริ่มต้น แกน x
        length = GetComponent<SpriteRenderer>().bounds.size.x; // length เก็บความกว้างของภาพ
    }


    void Update()
    {
        float distance = cam.transform.position.x * paralaxFactor; // distance เก็บระยะห่างระหว่างกล้องกับภาพ
        transform.position = new Vector3(startPosition + distance, transform.position.y, transform.position.z); // ย้ายภาพไป ตามตำแหน่งกล้อง

        if (!isThisOneObject) // เข็คเพื่อให้ Object บางอย่างไม่เกิดการ Loop ใน BackGround
        {
            float temp = cam.transform.position.x * (1 - paralaxFactor); // ระยะห่างระหว่างกล้องกับภาพ ใส่ใน temp
            //ย้ายตำแหน่งรูปไปหาก ระยะห่างกลับกล้องเกินตามความกว้างของภาพ
            if (temp > startPosition + length) 
            {
                startPosition += length;
            }
            else if (temp < startPosition - length)
            {
                startPosition -= length;
            }
        }
        
        
    }
}
