using UnityEngine;

//2°³ÀÇ ¼ö¸¦ ÀÔ·Â¹Þ¾Æ Â÷ÀÌ ¼ö¸¦ Ãâ·ÂÇÑ´Ù
public class NumberDifference : MonoBehaviour
{
    //Á¤¼öÇü º¯¼ö ¼±¾ðÇÏ°í 0À¸·Î ÃÊ±âÈ­
    public int first = 0;
    public int second = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //µÎ¼öÀÇ Â÷ÀÌ¸¦ ÀúÀåÇÏ´Â º¯¼ö
        int diff = 0;

        //µÎ¼ö¯M Â÷ÀÌ¸¦ ±¸ÇÏ´Â ½Ä, µÎ¼ö ºñ±³ ÈÄ Å«¼ö¿¡¼­ ÀÛÀº¼ö¸¦ ±¸ÇÑ´Ù
        if (first >= second)
        {
            diff = first - second;      //first°¡ secondº¸´Ù Å¬¶§
        }
        else
        {
            diff = second - first;      //second°¡ firstº¸´Ù Å¬¶§
        }
        //µÎ¼öÀÇ Â÷ÀÌ Ãâ·Â
        Debug.Log($"{first}¿Í {second}ÀÇ Â÷ÀÌ´Â {diff} ÀÌ´Ù");
    }
}


/*
[Q]
µÎ°³ÀÇ Á¤¼ö¸¦ ÀÔ·Â¹Þ¾Æ µÎ Á¤¼öÀÇ Â÷ÀÌ¸¦ ¾çÀÇ Á¤¼ö·Î ±¸ÇÏ½Ã¿À
first, second

[output]
{frist°ª} °ú {second} °ªÀÇ Â÷ÀÌ´Â {diff}ÀÌ´Ù
*/