using UnityEngine;
using UnityEngine.UI;

public class WeldingMinigameUI : MonoBehaviour
{
    [SerializeField] private Toggle[] jigsawPartToggles; // ช่องวางชิ้นส่วนตามเงา 3 จุด
    [SerializeField] private WeldingStation weldingStation;

    private void OnEnable()
    {
        foreach (var t in jigsawPartToggles)
        {
            if (t != null) t.isOn = false;
        }
    }

    // ผูกกับปุ่ม "จุดไฟเชื่อมประกอบ!"
    public void ConfirmWeld()
    {
        foreach (var t in jigsawPartToggles)
        {
            if (t != null && !t.isOn)
            {
                Debug.LogWarning("กรุณาวางชิ้นส่วนลงในเงาจิ๊กซอว์ให้ครบทุกจุดก่อนเชื่อม!");
                return;
            }
        }

        GameManager.Instance.IsWelded = true;
        weldingStation.OpenStationPanel(false);
        Debug.Log("[โต๊ะเชื่อม] เชื่อมประกอบตามเงาสำเร็จ!");
    }
}