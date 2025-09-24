using UnityEngine;
using AbstractNoteTest;

namespace AbstractNoteTest
{
    public class AbstractNote : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Squre 클래스의 인스턴스 생성
            Squre squre = new Squre(100);
            Debug.Log(squre.GetArea());

            //Cicle 클래스의 인스턴스 생성
            Circle circle = new Circle(10);
            Debug.Log(circle.GetArea());
        }

    }
}
