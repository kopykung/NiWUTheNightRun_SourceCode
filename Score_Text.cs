using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score_Text : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, 3 * Time.deltaTime , 0); //ให้อ็อบเจ็ตลอยขึ้นไป
        Invoke("Delete", 15); //หลังจากผ่านไป 15 วิจะเรียกฟังชั่นขึ้นมาเพื่อทำลายอ็อบเจ็ตนี้ทิ้งซะ
    }

    void Delete()
    {
        Destroy(gameObject); // ทำลาย Game Object นี้ทิ้ง
    }
}
