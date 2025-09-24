using UnityEngine;

namespace Field
{ 
    public class Schedule
    {
        //필드
        Schedule sc;



        //[1] 필드(전역변수) - 배열 선언하고 초기화
        string[] weekDays = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

        //[2] 매서드(인스턴스)
        void PrintWeekDays()
        {
            for (int i = 0; i < weekDays.Length; i++)

            { 
                Debug.Log(weekDays[i]);
            }
        }

    }
}
