using UnityEngine;
using System.Linq;

namespace Practice
{
    public class Min : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //변수 선언 및 초기화
            int[] numbers = { -2, -5, -4, -7 - 1 };
            //최소값 초기화는 가장 큰값으로 초기화
            int minValue = int.MaxValue;

            for (int i = 0; i < numbers.Length; i++)            
            {
                if (numbers[i] < minValue)
                {
                    minValue = numbers[i];
                }
            }

            Debug.Log($"최소값은 {minValue}");

            int minimumValue = numbers.Min();
            Debug.Log($"Linq 최소값은 {minValue}");

            

        }

    }
}

/*
 데이터 {-2, -5, -4, -7 -1}
입력된 데이터중 최소값을 구하세요

[output]
최소값은 -7

//-2, -5, -4, -7 -1

minavlue(최소값) -2 => minavlue(최소값) = -2
-2(minavlue) -5 
-5(minavlue) -4 
-5(minavlue) -7 
-7(minavlue) -1 
-7(minavlue)
*/