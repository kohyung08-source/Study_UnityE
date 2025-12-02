using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject popupPrefab;
    public Transform canvasTransform; // 어느 캔버스에서 생성할꺼냐
    public string TitleText; // 인스펙트에서 어느 팝업을 띄울지
    public string ContentText; // "

    public void OpenNoticePopup()
    {
        GameObject newPopup = Instantiate(popupPrefab, canvasTransform); // 생성한 팝업 변수
        Popup popupScript = newPopup.GetComponent<Popup>(); // 팝업 스크립트 변수

        popupScript.SetContent(this.TitleText, this.ContentText); // 팝업 내용 설정
    }
}
