using UnityEngine;
using TMPro;

public class Popup : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;

    public void SetContent(string title, string content) // 전역 void: 빈값, 이름(타이틀과 콘텐츠를 작성해야한다.= 매개 변숨)
    {
        titleText.text = title;
        contentText.text = content;
    }


    public void ClosePopup()
    {
        Destroy(gameObject); // 게임 오브젝트를 없앤다.(디스트로이 내에 내용을 없앤다.(씬에서 없앤다.)
    }
}