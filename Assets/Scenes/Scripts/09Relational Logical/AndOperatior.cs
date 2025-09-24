using UnityEngine;

public class AndOperatior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*//[1]  AndOperatior
        Debug.Log(true && true);   // 둘 다 참일 경우 : 참
        Debug.Log(true && false);  // 둘 중에 하나라도 거짓인 경우 : 거짓  
        Debug.Log(false && true);  // 둘 중에 하나라도 거짓인 경우 : 거짓
        Debug.Log(false && false); // 둘 다 거짓인 경우 : 거짓*/

        /*//[2] OrOperatior (Or 연산자)
        Debug.Log(true || true);   // 둘 다 참일 경우 : 참
        Debug.Log(true || false);  // 둘 중에 하나라도 참인 경우 : 참
        Debug.Log(false || true);  // 둘 중에 하나라도 참인 경우 : 참
        Debug.Log(false || false); // 둘 다 거짓인 경우 : 거짓*/

        /*//[3] NotOperatior (부정 연산자)
        Debug.Log(!true);   // 참이면 거짓이되고
        Debug.Log(!false);  // 거짓이면 참이 된다.
        Debug.Log(!!true);  // 부정 연산자를 두 번 사용하면 원래 값이 된다.
        Debug.Log(!!false); // 부정 연산자를 두 번 사용하면 원래 값이 된다.
        */

    }
}


/*
논리연산자(Logical Opeator) :
결과 : ture, false
[1] AndOperatior(And 연산자) : &&
: (앞,뒤) 둘다 참일 때만 참

[2] OrOperatior (Or 연산자) : ||
: (앞,뒤) 둘 중에 하나라도 참이면 참

[3] NotOperatior (부정 연산자) : !
: 참이면 거짓이되고, 거짓이면 참이 된다.

*/





