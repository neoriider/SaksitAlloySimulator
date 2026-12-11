using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CuttingMinigameUI : MonoBehaviour
{
    [SerializeField] private Slider positionSlider; // แถบเลื่อนแนวเหล็ก (0 ถึง 1)
    [SerializeField] private float targetLine = 0.5f; // ตำแหน่งเส้นประตรงกลาง
    [SerializeField] private PageManager pageManager; // ลาก GameSystem มาใส่ช่องนี้

    private bool isCutDone = false;

    private void OnEnable()
    {
        isCutDone = false;
        if (positionSlider != null) positionSlider.value = Random.Range(0.05f, 0.25f);
    }

    // ผูกกับปุ่ม "ตัดในจุดนี้!" ในหน้าต่างมินิเกม
    public void ConfirmCut()
    {
        if (isCutDone) return;
        isCutDone = true;

        float diff = Mathf.Abs(positionSlider.value - targetLine);
        float accuracy = Mathf.Clamp01(1f - (diff * 2.5f)); // ยิ่งใกล้ 0.5 คะแนนยิ่งเต็ม 1.0
        
        // บันทึกความแม่นยำไว้ใช้คิดคะแนนตอนส่งงานหน้า 5
        PlayerPrefs.SetFloat("CutAccuracy", accuracy);
        Debug.Log($"Cut Accuracy: {Mathf.RoundToInt(accuracy * 100)}%");

        StartCoroutine(GoToPage3());
    }

    private IEnumerator GoToPage3()
    {
        yield return new WaitForSeconds(0.6f);
        if (pageManager != null)
        {
            pageManager.SendMessage("ShowPage", 3, SendMessageOptions.DontRequireReceiver);
        }
    }
}