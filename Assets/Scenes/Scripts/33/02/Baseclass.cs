using UnityEngine;

namespace InteritanceBase
{
    //부모 클래스 - Base, Super
    public class Baseclass
    {
        public void Do()
        {
            Debug.Log("Base 클래스에 정의된 publice 메서드");
        }

        public void Run()
        {
            Debug.Log("Base 클래스에 정의된 private 메서드");
        }
    }
}
