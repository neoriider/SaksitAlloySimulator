using System.Collections.Generic;
using UnityEngine;

// ประเภทชิ้นงานหลัก
public enum ProductType { Gate, Fence, Window }

// ลายหล่ออัลลอย
public enum OrnamentType { None, Swan, Dragon, ThaiPattern }

// สีพ่นและอบ
public enum PaintColor { RawMetal, MatteBlack, BlackGold, WhiteGold }

// Struct สำหรับเก็บ "ภาพจำสถานะ" ในแต่ละขั้น เพื่อใช้กับ Stack (Undo)
[System.Serializable]
public struct WorkpieceSnapshot
{
    public ProductType productType;
    public OrnamentType ornament;
    public PaintColor color;
    public bool isCast;
    public bool isCut;
    public bool isBent;
    public bool isWelded;
    public bool isPainted;
    public float qualityScore;
}

public class AlloyWorkpiece : MonoBehaviour
{
    // Encapsulation: ซ่อนตัวแปรสถานะไม่ให้คลาสอื่นแก้ตรงๆ ต้องผ่านเมธอดเท่านั้น
    public ProductType CurrentType { get; private set; }
    public OrnamentType CurrentOrnament { get; private set; }
    public PaintColor CurrentColor { get; private set; }

    public bool IsCast { get; private set; }
    public bool IsCut { get; private set; }
    public bool IsBent { get; private set; }
    public bool IsWelded { get; private set; }
    public bool IsPainted { get; private set; }
    public float QualityScore { get; private set; }

    // Data Structure ตัวที่ 1: Stack สำหรับเก็บประวัติการทำเพื่อกด Undo
    private Stack<WorkpieceSnapshot> historyStack = new Stack<WorkpieceSnapshot>();

    // เริ่มต้นชิ้นงานใหม่
    public void StartNewWorkpiece(ProductType type)
    {
        historyStack.Clear();
        CurrentType = type;
        CurrentOrnament = OrnamentType.None;
        CurrentColor = PaintColor.RawMetal;
        IsCast = false;
        IsCut = false;
        IsBent = false;
        IsWelded = false;
        IsPainted = false;
        QualityScore = 100f;

        SaveSnapshot(); // บันทึกสถานะเริ่มต้นลง Stack
        Debug.Log($"[เริ่มงานใหม่] ประเภท: {CurrentType}");
    }

    // บันทึกสถานะปัจจุบันลง Stack ก่อนทำการเปลี่ยนแปลง
    private void SaveSnapshot()
    {
        WorkpieceSnapshot snap = new WorkpieceSnapshot
        {
            productType = CurrentType,
            ornament = CurrentOrnament,
            color = CurrentColor,
            isCast = IsCast,
            isCut = IsCut,
            isBent = IsBent,
            isWelded = IsWelded,
            isPainted = IsPainted,
            qualityScore = QualityScore
        };
        historyStack.Push(snap);
    }

    // เมธอด Undo: ดึงสถานะก่อนหน้าออกจาก Stack
    public bool UndoLastStep()
    {
        if (historyStack.Count <= 1)
        {
            Debug.LogWarning("ไม่มีขั้นตอนก่อนหน้าให้ย้อนกลับแล้ว!");
            return false;
        }

        historyStack.Pop(); // เอาสถานะปัจจุบันออก
        WorkpieceSnapshot previous = historyStack.Peek(); // อ่านสถานะก่อนหน้า

        CurrentType = previous.productType;
        CurrentOrnament = previous.ornament;
        CurrentColor = previous.color;
        IsCast = previous.isCast;
        IsCut = previous.isCut;
        IsBent = previous.isBent;
        IsWelded = previous.isWelded;
        IsPainted = previous.isPainted;
        QualityScore = previous.qualityScore;

        Debug.Log($"[Undo] ย้อนกลับเรียบร้อย! สถานะล่าสุด -> หล่อ:{IsCast}, ตัด:{IsCut}, ดัด:{IsBent}, เชื่อม:{IsWelded}, สี:{CurrentColor}");
        return true;
    }

    // --- ขั้นตอนการทำงานของช่าง (มีเงื่อนไขป้องกันการทำข้ามขั้น) ---

    public bool CastOrnament(OrnamentType ornament)
    {
        if (ornament == OrnamentType.None) return false;
        CurrentOrnament = ornament;
        IsCast = true;
        SaveSnapshot();
        Debug.Log($"[1. หล่อลาย] หล่อลาย {ornament} สำเร็จ!");
        return true;
    }

    public bool CutMetal(float accuracy)
    {
        if (IsCut) return false;
        IsCut = true;
        QualityScore *= accuracy;
        SaveSnapshot();
        Debug.Log($"[2. ตัดเหล็ก] ตัดเหล็กสำเร็จ! (ความแม่นยำ {accuracy * 100:F0}%)");
        return true;
    }

    public bool BendMetal(float accuracy)
    {
        if (!IsCut || IsBent)
        {
            Debug.LogWarning("ต้องตัดเหล็กก่อนถึงจะดัดได้!");
            return false;
        }
        IsBent = true;
        QualityScore *= accuracy;
        SaveSnapshot();
        Debug.Log($"[3. ดัดเหล็ก] ดัดโค้งตามแบบสำเร็จ! (ความแม่นยำ {accuracy * 100:F0}%)");
        return true;
    }

    public bool WeldParts()
    {
        if (!IsBent || !IsCast || IsWelded)
        {
            Debug.LogWarning("ต้องดัดเหล็กและหล่อลวดลายให้เสร็จก่อนเชื่อม!");
            return false;
        }
        IsWelded = true;
        SaveSnapshot();
        Debug.Log($"[4. เชื่อมประกอบ] เชื่อมโครงเข้ากับลาย {CurrentOrnament} เรียบร้อย!");
        return true;
    }

    public bool PaintProduct(PaintColor color)
    {
        if (!IsWelded)
        {
            Debug.LogWarning("ต้องเชื่อมประกอบให้เสร็จก่อนพ่นสี!");
            return false;
        }
        CurrentColor = color;
        IsPainted = true;
        SaveSnapshot();
        Debug.Log($"[5. พ่นสี] ทำสี {color} เรียบร้อย!");
        return true;
    }
}