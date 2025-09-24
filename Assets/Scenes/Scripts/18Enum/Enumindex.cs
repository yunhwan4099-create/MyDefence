using UnityEngine;

//[1] enum 정의, 선언
//enum의 값
//동물들을 구분하는 열거형
enum Animals
{
    Rabbit,
    Lion,
    sheep
}

enum Animale
{
    Horse,
    Dragon,   // 1-> 5
    Monkey
}
public class Enumindex : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[2] enum 사용 - 변수 선언
        Animals animal = Animals.Rabbit;
        int num = (int)animal;
        string str = animal.ToString();

        Debug.Log($"Animals.Rabbit: {num}, {str}");

        

     
        

    }
}
