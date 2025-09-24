using UnityEngine;

namespace Property
{
    public class ObjectInitializer : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Student 클래스의 인스턴스 생성
            Student s1 = new Student();
            s1.name = "홍길동";
            

            //개체이니셜 라이져를사용하여 개체 초기화
            Student s2 = new Student() { name = "백두산",  number = 2 };
            Debug.Log($"이름: {s2.name},  번호{s2.number}");

            Student s3 = new Student() { name = "장길산, Age = 16, Number = 3" };
            
            Debug.Log($"이름: {s3.name},  번호: {s3.number}");
        }
    }
}
