using UnityEngine;

public class LogicalPractice : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 3;
        int j = 5;
        bool a = true;

        a = (i == 3) && (j == 3); //
        Debug.Log($"r: {a}");            //

        a = (i == 3) || (j == 3); //
        Debug.Log($"r: {a}");     //

        a = (i >= 5); ; //
        Debug.Log($"r: {!a}");     //

        Debug.Log((1 == 1) || (1 != 1));     //

        Debug.Log(!(1 == 1));     //
    }
    }
