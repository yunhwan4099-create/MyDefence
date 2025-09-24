using UnityEngine;

//동물들을 관리하는 enum

enum animalw
{
    Chinken,
    Dog,
    Pig
}
public class EnumSwich : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animalw animal = animalw.Pig;
        PrintAnimal(animal);
    }

    //열거형 Animalw의 변수를 매개변수로 받아서 한글 동물이름을 출력하는 기능 구현
    void PrintAnimal(animalw ani)
    {
        //값을 비교해서 분기
        switch (ani)
        {
            case animalw.Chinken:
                Debug.Log("닭");
                break;

            case animalw.Dog:
                Debug.Log("개");
                break;
                
            case animalw.Pig:
                Debug.Log("돼지");
                break;

                
        }
    }
}
