using UnityEngine;

public class TypeConversionError : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[1] long 형식 변수 선언하고 가장 큰 수를 저장
        long l = long.MaxValue;
        Debug.Log($"l의 값: {l}");

    }
}
