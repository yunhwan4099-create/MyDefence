using UnityEngine;

//불(bool) 데이터 형식 : 논리 자료형 true(참), false(거짓) 값만 저장

public class BooleanDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[1] bool형 변수 선언 및 초기화
        // bool bin = true; // 사용되지 않으므로 제거하여 경고 해결
        bool isOut = false;

        //[2] 사용하기
        if (!isOut)
        {
            Debug.Log("isOut은 false입니다.");
        }
        //[2] 사용하기

    }
}
