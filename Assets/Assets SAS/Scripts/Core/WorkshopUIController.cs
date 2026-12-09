using UnityEngine;
using UnityEngine.UI;

public class WorkshopUIController : MonoBehaviour
{
    [Header("Core References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AlloyWorkpiece currentWorkpiece;

    [Header("Text Displays (Legacy UI Text)")]
    [SerializeField] private Text moneyAndQueueText;
    [SerializeField] private Text orderDetailsText;
    [SerializeField] private Text workpieceStatusText;
    [SerializeField] private Text feedbackMessageText;

    [Header("Visual Representation (Optional)")]
    [SerializeField] private Image workpiecePreviewImage;

    private void Update()
    {
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (gameManager == null || currentWorkpiece == null) return;

        // 1. แสดงเงินและจำนวนคิวที่เหลือ (Queue)
        moneyAndQueueText.text = $"เงินทุนร้าน: {gameManager.PlayerMoney:N0} บาท  |  คิวลูกค้าที่เหลือ: {gameManager.RemainingOrdersCount} คิว";

        // 2. แสดงใบสั่งงานลูกค้าคนปัจจุบัน
        CustomerOrder currentOrder = gameManager.GetCurrentOrder();
        if (gameManager.IsGameOver)
        {
            orderDetailsText.text = gameManager.PlayerMoney > 0
                ? "ยินดีด้วย! คุณเคลียร์ออเดอร์ทั้งหมดสำเร็จแล้ว!"
                : "GAME OVER! โรงงานขาดทุนจนเงินหมด";
        }
        else if (currentOrder != null)
        {
            orderDetailsText.text = currentOrder.GetOrderDescription();
        }

        // 3. แสดงสถานะชิ้นงานปัจจุบันบนโต๊ะช่าง
        string typeStr = currentWorkpiece.CurrentType.ToString();
        string ornamentStr = currentWorkpiece.IsCast ? currentWorkpiece.CurrentOrnament.ToString() : "ยังไม่หล่อ";
        string stepCut = currentWorkpiece.IsCut ? "[ตัดแล้ว]" : "[รอตัด]";
        string stepBend = currentWorkpiece.IsBent ? "[ดัดแล้ว]" : "[รอดัด]";
        string stepWeld = currentWorkpiece.IsWelded ? "[เชื่อมแล้ว]" : "[รอเชื่อม]";
        string stepPaint = currentWorkpiece.IsPainted ? $"[พ่นสี {currentWorkpiece.CurrentColor}]" : "[เหล็กดิบ]";

        workpieceStatusText.text =
            $"ชิ้นงานบนโต๊ะ: {typeStr} | ลายหล่อ: {ornamentStr}\n" +
            $"สถานะ: {stepCut} -> {stepBend} -> {stepWeld} -> {stepPaint}\n" +
            $"ความแม่นยำงานช่าง: {currentWorkpiece.QualityScore:F0}%";

        // เปลี่ยนสีรูปภาพตัวอย่างชิ้นงานตามสีที่พ่น (ถ้าใส่ Image ไว้)
        if (workpiecePreviewImage != null)
        {
            workpiecePreviewImage.color = GetColorFromEnum(currentWorkpiece.CurrentColor);
        }
    }

    private Color GetColorFromEnum(PaintColor paint)
    {
        switch (paint)
        {
            case PaintColor.MatteBlack: return new Color(0.2f, 0.2f, 0.2f);
            case PaintColor.BlackGold: return new Color(0.85f, 0.65f, 0.13f); // สีทองเข้ม
            case PaintColor.WhiteGold: return new Color(0.95f, 0.92f, 0.8f);  // สีขาวครีมทอง
            default: return Color.gray; // เหล็กดิบ
        }
    }
}