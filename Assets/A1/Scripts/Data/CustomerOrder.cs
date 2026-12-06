using UnityEngine;

[System.Serializable]
public class CustomerOrder
{
    public string customerName;
    public ProductType requiredType;
    public OrnamentType requiredOrnament;
    public bool requiresPaint;        // ลูกค้าต้องการทำสีเพิ่มหรือไม่
    public PaintColor requiredColor;
    public int rewardMoney;

    public CustomerOrder(string name, ProductType type, OrnamentType ornament, bool paint, PaintColor color, int reward)
    {
        customerName = name;
        requiredType = type;
        requiredOrnament = ornament;
        requiresPaint = paint;
        requiredColor = color;
        rewardMoney = reward;
    }

    // คำนวณคะแนนความถูกต้องของชิ้นงาน (0.0 - 1.0)
    public float EvaluateWorkpiece(AlloyWorkpiece workpiece)
    {
        // 1. เช็กพื้นฐาน: ต้องเชื่อมประกอบเสร็จสมบูรณ์ก่อนส่งงานเสมอ
        if (!workpiece.IsWelded)
        {
            Debug.LogWarning("ส่งงานไม่ผ่าน! ยังเชื่อมชิ้นงานไม่เสร็จเลย");
            return 0f;
        }

        float score = 1.0f;

        // 2. เช็กประเภทชิ้นงาน (ประตู / รั้ว / หน้าต่าง)
        if (workpiece.CurrentType != requiredType)
        {
            score -= 0.4f;
        }

        // 3. เช็กลายหล่ออัลลอย (หงส์ / มังกร / ลายไทย)
        if (workpiece.CurrentOrnament != requiredOrnament)
        {
            score -= 0.3f;
        }

        // 4. เช็กเงื่อนไขการทำสี (ถ้าสั่งทำสีต้องตรงสี / ถ้าไม่สั่งทำสีต้องเป็นเหล็กดิบ)
        if (requiresPaint)
        {
            if (!workpiece.IsPainted || workpiece.CurrentColor != requiredColor)
                score -= 0.3f;
        }
        else
        {
            if (workpiece.IsPainted)
                score -= 0.2f; // ทำเกินสเปกที่สั่ง
        }

        // นำคะแนนสเปกมาคูณกับความแม่นยำในการตัดและดัด (QualityScore)
        float finalAccuracy = Mathf.Clamp01(score) * (workpiece.QualityScore / 100f);
        return finalAccuracy;
    }

    // แปลงข้อมูลออเดอร์เป็นข้อความภาษาไทยสำหรับโชว์บนหน้าจอ UI
    public string GetOrderDescription()
    {
        string typeStr = requiredType == ProductType.Gate ? "ประตูรั้วอัลลอย" :
                         requiredType == ProductType.Fence ? "แผงรั้วอัลลอย" : "เหล็กดัดหน้าต่าง";

        string ornamentStr = requiredOrnament == OrnamentType.Swan ? "ลายหงส์คู่" :
                             requiredOrnament == OrnamentType.Dragon ? "ลายมังกรทอง" : "ลายกนกไทย";

        string paintStr = requiresPaint ? $"พ่นสี {requiredColor}" : "ไม่ต้องทำสี (งานเหล็กดิบ)";

        return $"ลูกค้า: {customerName}\nต้องการ: {typeStr} ({ornamentStr})\nการทำสี: {paintStr}\nค่าจ้าง: {rewardMoney:N0} บาท";
    }
}