using UnityEngine;

namespace Method
{
    //[4] 가변형 전달 방법 (prarams int[] numbers)
    public class ParameterParams : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Log(SumAll(3, 4));
            Debug.Log(SumAll(3, 4, 5));
            Debug.Log(SumAll(3, 4, 5, 6));
        }

        //매개변수로 받은 정수들의 합을 구하는 메서드 - SumAll
        private int SumAll(params int[] numbers)
            
        {
            int sum = 0;

            for (int i = 0; i < numbers.Length; i++)
            { 
                sum += numbers[i];
            }

            return sum;
        }

    }
}
