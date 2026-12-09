using UnityEngine;
using UnityEngine.UI;

public class CuttingMinigameUI : MonoBehaviour
{
    [SerializeField] private Slider positionSlider; // แถบเลื่อนท่อนเหล็ก (0 ถึง 1)
    [SerializeField] private float targetLine = 0.5f; // ตำแหน่งเส้นประตรงกลาง
    [SerializeField] private CuttingStation cuttingStation;

    private void OnEnable()
    {
        if (positionSlider != null) positionSlider.value = Random.Range(0.05f, 0.25f);
    }

    // ผูกกับปุ่ม "สับใบมีดตัด!" ในหน้าต่างมินิเกม
    public void ConfirmCut()
    {
        float diff = Mathf.Abs(positionSlider.value - targetLine);
        float accuracy = Mathf.Clamp01(1f - (diff * 1.5f)); // ยิ่งใกล้ 0.5 คะแนนยิ่งเต็ม 1.0
        cuttingStation.CompleteCut(accuracy);
    }
}