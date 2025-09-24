using UnityEngine;

namespace InterfaceDemoTest
{
    //강아지를 관리하는 클래스
    //인터페이스는 다중 상속이 가능, 클래스는 다중 상속이 불가능
    public class Dog : IAnimal, IDog
    {
        public void Eat()
        {
            Debug.Log("먹다");
        }

        public void Yelp()
        {
            Debug.Log("");
        }

    }
}
