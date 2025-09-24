using UnityEngine;


namespace InterintanceProtedTest
{
    public class InteritanceProtected : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       

            //[2]자식클래스 인스턴스 생성
            ChildClass child = new ChildClass();
            //child.PrintMessage();     //protected (보호수준 때문) 접근 불가
            child.PrintMessage2();
        }

    }
}
