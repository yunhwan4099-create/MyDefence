using UnityEngine;
//using System;

public class DataTimeDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[1]현재 시간 출력 :DataTime 구조체 이용
        Debug.Log($"현재시간: {System.DateTime.Now}");

        //[2]년, 월, 일, 시, 분, 초
        Debug.Log($"현재시간: {System.DateTime.Now.Year}");
        Debug.Log($"현재시간: {System.DateTime.Now.Month}");
        Debug.Log($"현재시간: {System.DateTime.Now.Day}");
        Debug.Log($"현재시간: {System.DateTime.Now.Hour}");
        Debug.Log($"현재시간: {System.DateTime.Now.Minute}");
        Debug.Log($"현재시간: {System.DateTime.Now.Second}");
    }
}
