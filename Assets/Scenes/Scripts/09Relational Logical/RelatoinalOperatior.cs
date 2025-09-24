using UnityEngine;

// RelatoinalOperatior(관계연산자, 비교연산자)
// < (작음), <=(작거나 같음), > (큼), >=(크거나 같음), ==(같음), !=(다름)
// 결과 : true(참), false(거짓)
public class RelatoinalOperatior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int x = 3;
        int y = 5;

        Debug.Log(x < y);  // x(3)는 y(5)보다 작다
        Debug.Log(x <= y); // x(3)는 y(5)보다 작거나 같다
        Debug.Log(x > y);  // x(3)는 y(5)보다 크다
        Debug.Log(x >= y); // x(3)는 y(5)보다 크거나 같다
        Debug.Log(x == y); // x(3)는 y(5)와 같다
        Debug.Log(x != y); // x(3)는 y(5)와 다르다

        Debug.Log("AAA" == "aaa"); //대소문자 구분

    }
}
