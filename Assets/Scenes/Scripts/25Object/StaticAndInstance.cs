using UnityEngine;

//정적(static, shared) 멤버와 인스턴스(Instance)
//SharedAndInstance 클래스 선언

public class SharedAndInstance
{
    //정적(static, shared) 맴버 함수
    public static void StaticMember() => Debug.Log("[1] StaticMember");

    //인스턴스(Instance) 맴버 함수
    public void InstanceMember() => Debug.Log("[1] Instance Member"); 
}

public class StaticAndInstance : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[1] 정점 맴버 사용(매서드 호출)
        //클래스이름.정적맴버매서드이름()
        SharedAndInstance.StaticMember();

        //[2]인스턴스 맴버 사용
        //인스턴스 멤버가 속해 있는 클래스의 인스턴스를 생성화고
        //생성된 인스턴스이름.인스턴스맴버메서드이름() 으로 호출
        SharedAndInstance obj = new SharedAndInstance();
        obj.InstanceMember();
    }
}
