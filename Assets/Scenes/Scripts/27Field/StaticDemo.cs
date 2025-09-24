using UnityEngine;

namespace Field
{
    public class StaticDemo : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Truck 클레스의 정적(static) 맴버 사용하기
            // 클래스이름.정적맴버이름 으로 접근해서 사용한다
            Truck.name = "홍길동";
            string tName = Truck.name;
            Debug.Log(tName);

            //Truck.age = 20;

            //Truck 클레스에 인스턴스(Instance) 멤버 사용하기
            //Truck 클레스의 인스턴스(instance) 생성
            //생성된 인스턴스(instance)이름.인스턴스맴버이름 으로 접근해서 사용
            Truck truck = new Truck();
            //truck.age = 20; (보호수준 에러, private)
            truck.SetAge(20);
            Debug.Log(truck.GetAge());

        }

    }
}
