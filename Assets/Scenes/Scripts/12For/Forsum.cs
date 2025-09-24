using UnityEngine;

public class Forsum : MonoBehaviour
{
    //입력 변수 선언 및 초기화
    public int n = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 1부터 20까지 짝수의 합을 출력하는 프로그램 구현
        int sum = 0;

        for (int i = 2; i <= 20; i += 2)
        {
            sum += i; // IDE0054: 복합형 할당 사용
        }
        Debug.Log($"1부터 20까지 짝수의 합은 {sum}");

        // n까지의 합을 출력 (n이 0이면 0 출력)
        int sumN = 0;
        for (int i = 1; i <= n; i++)
        {
            sumN += i;
        }
        Debug.Log($"1부터 {n}까지는 {sumN}");
    }
}


