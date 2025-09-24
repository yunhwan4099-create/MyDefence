using UnityEngine;

public class ArrayIndex : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //크기가 3인 정수형 배열을 선언하고 초기화
        int[] numbers = { 1, 2, 3 };

        Debug.Log($"배열의 길이: {numbers.Length}"); //3 , 0 ~ n-1

        //배열의 인덱스를 관리하는 변수로 0으로 초기화(0, 1, 2)
        // int index = 0; // 사용되지 않는 변수이므로 제거하여 CS0219, IDE0059 해결

        /*Debug.Log(numbers[index++]);    //numbers[0] 출력 -> index 1
        Debug.Log(numbers[index++]);    //numbers[1] 출력 -> index 2
        Debug.Log(numbers[index++]);    //numbers[2] 출력 -> index 3

        Debug.Log(numbers[--index]);    //numbers[2] 출력 -> index 3
        Debug.Log(numbers[--index]);    //numbers[1] 출력 -> index 2
        Debug.Log(numbers[--index]);    //numbers[0] 출력 -> index 1*/

        Debug.Log(numbers[3]);

    }
}
