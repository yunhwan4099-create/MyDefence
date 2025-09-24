using UnityEngine;

public class ForPractice : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int sum = 0;
        int n = 100; // n을 100으로 선언하여 오류 수정

        for (int i = 1; i <= n; i++) // 1부터 100까지 반복
        {
           /* if (i % 3 == 0 || i % 4 == 0) // i로 조건 수정
            {
                sum = sum + i; // i를 더하도록 수정
            }*/

            if(i % 3 == 0)
            {
                sum = i;
            }

            if(i % 4 == 0)
            {
                sum = i;
            }
        }
        Debug.Log(sum);
    }
}

/*
[Q]
1부터 100까지의 정수 중에서 3의 배수 또는 4의 배수 들의 합을 구하는 프로그램 출력 
 */