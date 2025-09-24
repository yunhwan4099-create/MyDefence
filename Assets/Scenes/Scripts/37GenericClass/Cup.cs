using UnityEngine;

namespace Generic
{
    public class Water { }

    public class Coffee { }

    //클래스이름<T> 형태로 제네릭 클래스 선언    
    
        //T타입의 속성 맴버
        public class Cup<T>
        {
            public T Content { get; set; }  
        }
    
}
