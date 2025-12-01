using UnityEngine;

public class Control : MonoBehaviour
{
    public int a;
    public int b;
    public string fruit;
    public int[] arr2 = new int[3];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (a > b)
        {
            Debug.Log("a 가 b 보다 큽니다.");
        }
        else if (a < b)
        {
            Debug.Log("b 가 a 보다 큽니다.");
        }
        else
        {
            Debug.Log("a 와 b 는 같습니다.");
        }

        switch (this.fruit)
        {
            case "사과":
                Debug.Log("사과는 빨갛습니다.");
                break;

            case "바나나":
                Debug.Log("바나나는 노랗습니다.");
                break;

            case "포도":
                Debug.Log("포도는 보라색 입니다.");
                break;

            default:
                Debug.Log("알 수 없는 과일입니다.");
                break;

                for (int i = 0; i < 5; i++)
                {
                    Debug.Log("i 의 값: " + i);
                }


                while (a < 10)
                {
                    Debug.Log("a 의 값: " + a);
                    a++;
                }
                do
                {
                    Debug.Log("b의 값:" + b);
                    b--;

                } while (b > 0);

                string[] arr = new string[5];

                arr[0] = "강대원";
                arr[1] = "민영희";
                arr[2] = "박두팔";
                arr[3] = "안선생";
                arr[4] = "함수빈";

                for (int i = 0; i < 6; i++)
                {
                    Debug.Log(arr[i]);
                }

                int[] scores = { 90, 85, 78, 92, 88 };

                for (int i = 0; i < arr2.Length; i++)
                {
                    Debug.Log("배열의 값" + i + ": " + arr2[i]);
                }

                int[,] samsam = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 }, { 10, 11, 12 } };
                Debug.Log(samsam[3, 2]);

        }

    }
}

