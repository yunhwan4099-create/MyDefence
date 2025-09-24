using UnityEngine;

//학생들의 성적을 관리하는 구조체
struct Student
{
    public int number;      //번호
    public string name;     //이름
    public Score score;     //중첩 구조체
}

//과목별 점수를 관리하는 구조체
struct Score
{
    public int kor;
    public int eng;
}

public class StucturePractice : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[1]구조체 사용 - 배열 변수 선언, 요소수 생성
        Student[] s = new Student[3];

        //구조체 변수들 초기화
        s[0].number = 0;
        s[0].name = "홍길동";
        s[0].score.kor = 100;
        s[0].score.eng = 90;

        s[1].number = 0;
        s[1].name = "백두산";
        s[1].score.kor = 90;
        s[1].score.eng = 85;

        s[2].number = 0;
        s[2].name = "임꺽정";
        s[2].score.kor = 98;
        s[2].score.eng = 80;

        //사용 - 학생 성적표 출력
        for(int i = 0; i < s.Length; i++)
        {
            Debug.Log($"{s[i].number} - {s[i].name}: 국어 {s[i].score} - 수학 {s[i].score} - 영어{s[i].score}");
            
        }
    }
}
