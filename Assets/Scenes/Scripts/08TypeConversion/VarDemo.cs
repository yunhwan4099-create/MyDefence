using UnityEngine;

// var 암시적으로 형식화된 로컬 변수
public class VarDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 1234;               //정수
        string s = "안녕하세요";    //문자열
        char c = 'a';               //문자
        double d = 3.14;            //실수형

        Debug.Log(i.GetType());
        Debug.Log(s.GetType());
        Debug.Log(c.GetType());
        Debug.Log(d.GetType());

        var name ="홍길동";        // "홍길동" 값을 보고 name변수의 타입을 string으로 결정
        Debug.Log(name);
        Debug.Log(name.GetType());

        var verison = 8.0;         // 8.0 값을 보고 verison 변수의 타입을 double형로 결정
        Debug.Log(verison); 
        Debug.Log(verison.GetType());

        var number = 1;            // 1 값을 보고 number 변수의 타입을 int형으로 결정
        Debug.Log(number);
        Debug.Log(number.GetType());

    }
}
