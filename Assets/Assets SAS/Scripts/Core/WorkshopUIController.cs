using UnityEngine;
using UnityEngine.UI;

public class WorkshopUIController : MonoBehaviour
{
    [Header("Text Displays (Legacy UI Text)")]
    [SerializeField] private Text moneyAndQueueText;   // แสดงเงินทุนและจำนวนคิว
    [SerializeField] private Text blueprintManualText; // สมุดคู่มือแบบแปลนของออเดอร์ปัจจุบัน
    [SerializeField] private Text workbenchStatusText; // รายการเหล็กที่เบิกมาวางบนโต๊ะ

    private void Update()
    {
        if (GameManager.Instance == null) return;
        UpdateTopBar();
        UpdateBlueprintManual();
        UpdateWorkbenchStatus();
    }

    private void UpdateTopBar()
    {
        if (moneyAndQueueText == null) return;
        int money = GameManager.Instance.PlayerMoney;
        int queueCount = GameManager.Instance.RemainingOrdersCount;

        if (GameManager.Instance.IsGameOver)
        {
            string endMsg = money > 0 ? $"จบเกม! กำไรสุทธิ {money:N0} บาท" : "GAME OVER! เงินทุนหมด";
            moneyAndQueueText.text = endMsg;
        }
        else
        {
            moneyAndQueueText.text = $"เงินทุนร้าน: {money:N0} บาท  |  คิวลูกค้าที่รอ: {queueCount} คิว";
        }
    }

    private void UpdateBlueprintManual()
    {
        if (blueprintManualText == null) return;
        BlueprintOrder current = GameManager.Instance.GetCurrentOrder();
        blueprintManualText.text = current != null 
            ? current.GetManualText() 
            : "เคลียร์ใบสั่งงานครบทุกคิวแล้ว!";
    }

    private void UpdateWorkbenchStatus()
    {
        if (workbenchStatusText == null) return;
        var pieces = GameManager.Instance.GetWorkbenchPieces();

        if (pieces.Count == 0)
        {
            workbenchStatusText.text = "โต๊ะช่างว่างเปล่า (กดเบิกเหล็กจากคลังด้านล่างตามคู่มือ)";
            return;
        }

        string status = $"<b>เหล็กบนโต๊ะช่าง ({pieces.Count} เส้น):</b>\n";
        for (int i = 0; i < pieces.Count; i++)
        {
            var p = pieces[i];
            string pointer = (i == GameManager.Instance.SelectedPieceIndex) ? "▶ [กำลังเลือก] " : "   ";
            string tags = "";
            if (p.isCut) tags += "[ตัดแล้ว] ";
            if (p.isBent) tags += "[ดัดแล้ว] ";
            if (p.isTwisted) tags += "[บิดแนวตั้ง] ";

            status += $"{pointer}{p.GetDisplayName()} {tags}\n";
        }

        status += $"\nสถานะการเชื่อมประกอบ: {(GameManager.Instance.IsWelded ? "<color=green>เชื่อมสำเร็จ</color>" : "ยังไม่เชื่อม")}";
        workbenchStatusText.text = status;
    }
}