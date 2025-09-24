using UnityEngine;

// 잘못된 중괄호 블록 제거

public class Operator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(3 + 5); // 결과는 8
        Debug.Log(3 - 5); // 결과는 -2
        Debug.Log(3 * 5); // 결과는 15
        Debug.Log(3 / 5f); // 결과는 0.6
    }

}
