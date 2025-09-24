using UnityEngine;

// 숫자 이외의 데이처 형식: Blool, char, string
// char(문자) 데이터 형식
public class dharacterDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //[1]char형 변수 선언 및 초기화
        char grade = 'A';
        char kor = '한';

        //[2] 사용하기
        Debug.Log("학점: " + grade);
        Debug.Log("한글 문자: " + kor);
    }
}

