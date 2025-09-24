using UnityEngine;

public class inyParse : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //문자를 수로 변환

        string strNumber = "12345";
        int number = int.Parse(strNumber);
        Debug.Log($"{number} - {number.GetType()}");

        int number2 = int.Parse(strNumber);
        Debug.Log($"{number2} - {number2.GetType()}");

        int number3 = int.Parse(strNumber);
        Debug.Log($"{number3} - {number3.GetType()}");


    }
}
