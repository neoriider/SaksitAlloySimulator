using UnityEngine;
using UnityEngine.UI;

public class BendingMinigameUI : MonoBehaviour
{
    [SerializeField] private Button[] checkpointButtons; // ปุ่มจุดที่ 1, 2, 3 ตามเส้นเงาโค้ง
    [SerializeField] private Toggle verticalTwistToggle; // ติ๊กถูก "บิดเกลียวแนวตั้ง" (สำหรับเหล็กเหลี่ยม)
    [SerializeField] private BendingStation bendingStation;

    private int nextPoint = 0;

    private void OnEnable()
    {
        nextPoint = 0;
        if (verticalTwistToggle != null) verticalTwistToggle.isOn = false;

        for (int i = 0; i < checkpointButtons.Length; i++)
        {
            int index = i;
            checkpointButtons[i].GetComponent<Image>().color = Color.yellow;
            checkpointButtons[i].onClick.RemoveAllListeners();
            checkpointButtons[i].onClick.AddListener(() => HitCheckpoint(index));
        }
    }

    private void HitCheckpoint(int index)
    {
        if (index != nextPoint) return; // ต้องกดเรียง 1 -> 2 -> 3 ตามเส้นโค้ง

        checkpointButtons[index].GetComponent<Image>().color = Color.green;
        nextPoint++;

        if (nextPoint >= checkpointButtons.Length)
        {
            bool twisted = verticalTwistToggle != null && verticalTwistToggle.isOn;
            bendingStation.CompleteBend(twisted, 1.0f);
        }
    }
}