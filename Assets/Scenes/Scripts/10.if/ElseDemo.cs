using UnityEngine;

// else문 : 아니면
public class ElseDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (1 == 1) // 항상 참이므로 else 블록은 절대 실행되지 않음
        {
            //실행문 1
            Debug.Log("조건식이 참이면 실행문1을 실행합니다");
        }
        // else 블록 제거 또는 조건을 동적으로 변경
        // CS0162 오류를 방지하려면 조건식이 항상 참/거짓이 아니어야 합니다.
    }
}
/*
 else문 : 아니면
if 조건식이 참일때면 else 실행문2는 실행하지 않습니다
if 조건식이 거짓일대면 else 실행문2를 실행합니다

if(조건식)
{
    //실행문1
}
else
{
    //실행문2
}
//실행문3 */