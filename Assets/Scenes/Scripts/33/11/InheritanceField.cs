using UnityEngine;
using InheritanceFieldTest;


using Inheritance;

namespace Inheritance
{
    public class InheritanceField : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //SubClassd의 인스턴스 생성
            SubClass sub = new SubClass();
            sub.SerWord("필드 숨기기 및 자식 클래스에게만 멤버 상속");
            Debug.Log(sub.GetWord());
        }

    }
}
