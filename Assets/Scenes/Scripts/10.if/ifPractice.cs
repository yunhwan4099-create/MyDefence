using UnityEngine;
public class ifPractice : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int x = 10;

        // x 변수를 사용하여 경고 및 진단 코드 해결
        if (x == 10)
        {
            Debug.Log("x는 10입니다");
        }

        if (x != 20)
        {
            Debug.Log("x는 20이 아닙니다");
        }

        //문자열 비교
        string s1 = "Hello";
        string s2 = "Hello";

        //만약 s1과 s2가 같으면 Same이라고 출력
        if (s1 == s2)
        {
            Debug.Log("Same");
        }

        //부정
        bool bln = false;

        // !bln 값이 참이면 실행문을 실행
        if (!bln)
        {
            //실행문
            Debug.Log($"bln: !false -> true");
        }

        if (bln == false)
        {
            //실행문
            Debug.Log($"b");
        }

        //실행문
        Debug.Log($"b");
    }
}
