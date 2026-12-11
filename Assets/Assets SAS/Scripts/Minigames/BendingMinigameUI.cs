using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class BendingMinigameUI : MonoBehaviour
{
    [SerializeField] private Button[] checkpointButtons; // ปุ่มจุดที่ 1, 2, 3 ตามเส้นโค้ง
    [SerializeField] private Toggle verticalTwistToggle; // ติ๊กถูก "บิดเกลียวแนวตั้ง"
    [SerializeField] private PageManager pageManager;    // ลาก GameSystem มาใส่ช่องนี้

    private int nextPoint = 0;
    private bool isBendDone = false;

    private void OnEnable()
    {
        nextPoint = 0;
        isBendDone = false;
        if (verticalTwistToggle != null) verticalTwistToggle.isOn = false;

        for (int i = 0; i < checkpointButtons.Length; i++)
        {
            int index = i;
            Button btn = checkpointButtons[i];
            btn.GetComponent<Image>().color = Color.yellow;
            btn.onClick.RemoveAllListeners();

            // เพิ่มระบบจับการลากเมาส์ผ่านปุ่ม (ไม่ต้องคลิกทีละอัน)
            EventTrigger trigger = btn.GetComponent<EventTrigger>();
            if (trigger == null) trigger = btn.gameObject.AddComponent<EventTrigger>();
            trigger.triggers.Clear();

            // 1. ตอนกดเมาส์ลงครั้งแรก (เผื่อเริ่มกดที่จุด 1)
            EventTrigger.Entry downEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            downEntry.callback.AddListener((data) => { HitCheckpoint(index); });
            trigger.triggers.Add(downEntry);

            // 2. ตอนลากเมาส์ค้างผ่านปุ่ม (PointerEnter ขณะกดเมาส์ค้างอยู่)
            EventTrigger.Entry enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enterEntry.callback.AddListener((data) => {
                if (Input.GetMouseButton(0)) HitCheckpoint(index);
            });
            trigger.triggers.Add(enterEntry);
        }
    }

    private void HitCheckpoint(int index)
    {
        if (isBendDone) return;
        if (index != nextPoint) return; // ต้องลากเรียง 1 -> 2 -> 3 ตามลำดับ

        checkpointButtons[index].GetComponent<Image>().color = Color.green;
        nextPoint++;

        if (nextPoint >= checkpointButtons.Length)
        {
            isBendDone = true;
            bool twisted = verticalTwistToggle != null && verticalTwistToggle.isOn;
            PlayerPrefs.SetInt("IsBentTwisted", twisted ? 1 : 0);

            StartCoroutine(GoToPage4());
        }
    }

    private IEnumerator GoToPage4()
    {
        yield return new WaitForSeconds(0.6f);
        if (pageManager != null)
        {
            pageManager.SendMessage("ShowPage", 4, SendMessageOptions.DontRequireReceiver);
        }
    }
}