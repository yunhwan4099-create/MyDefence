using UnityEngine;

namespace Practice
{
    public class BClass : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //AClass의 인스턴스 맴버 함수 호출하기
            //AClass의 인스턴스 생성
            AClass aClass = new AClass();
            aClass.printWeekDays();

            //AClass의 정적(static) 맴버 호출해서 반환받은 값 출력하기
            //AClass이름.정적 맴버 함수 이름
            Debug.Log(AClass.Sum(5, 6));
        }

    }
}

/*
1) Monobehaviour 클래스를 상속받는 BClass 만들기
2) AClass의 인스턴스 맴버 함수 호출하기
3) AClass의 정적(static) 맴버 호출해서 반환받은 값 출력하기
: 매개변수 (5,6)

 */