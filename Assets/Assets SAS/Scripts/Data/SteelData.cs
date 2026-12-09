using System.Collections.Generic;
using UnityEngine;

// 1. ทรงเหล็ก 2 แบบ
public enum SteelShape { Round, Square } // กลม, สี่เหลี่ยม

// 2. ขนาดเหล็ก 3 ขนาด (รวมเป็น 6 ชนิด)
public enum SteelSize { S, M, L }

// ลายหล่อพรีเซ็ต และ สีพ่นพรีเซ็ต
public enum OrnamentPreset { None, Swan, Dragon, ThaiPattern }
public enum PaintPreset { RawMetal, MatteBlack, BlackGold, WhiteGold }

// ข้อมูลท่อนเหล็ก 1 เส้นที่ผู้เล่นหยิบมาทำ
[System.Serializable]
public class SteelPiece
{
    public SteelShape shape;
    public SteelSize size;
    public bool isCut;
    public bool isBent;
    public bool isTwisted; // สำหรับเหล็กสี่เหลี่ยมบิดแนวตั้ง
    public float accuracy; // คะแนนความแม่นยำจากการตัด/ดัด (0-1)

    public SteelPiece(SteelShape shape, SteelSize size)
    {
        this.shape = shape;
        this.size = size;
        this.isCut = false;
        this.isBent = false;
        this.isTwisted = false;
        this.accuracy = 1f;
    }

    public string GetDisplayName()
    {
        string shapeTh = shape == SteelShape.Round ? "เหล็กกลม" : "เหล็กสี่เหลี่ยม";
        return $"{shapeTh} ({size})";
    }
}

// โครงสร้างคู่มือ/แบบแปลนของลูกค้าแต่ละคิว
[System.Serializable]
public class BlueprintOrder
{
    public string customerName;
    public string productTitle;
    
    // รายการเหล็กที่คู่มือระบุว่าต้องใช้
    public List<SteelPiece> requiredSteels = new List<SteelPiece>();
    
    // เงื่อนไขขั้นตอนที่ออเดอร์นี้บังคับทำ (เพื่อไล่ระดับความง่าย -> ยาก)
    public bool needCut;
    public bool needBend;
    public bool needTwist;
    public OrnamentPreset requiredOrnament;
    public PaintPreset requiredPaint;
    public int rewardMoney;

    // สร้างข้อความแสดงบน "สมุดคู่มือแบบแปลน" ให้ผู้เล่นอ่าน
    public string GetManualText()
    {
        string steelList = "";
        foreach (var s in requiredSteels)
        {
            steelList += $"- {s.GetDisplayName()}\n";
        }

        string steps = "ขั้นตอน: หยิบเหล็ก";
        if (needCut) steps += " -> ตัดตามเส้นประ";
        if (needBend) steps += " -> ดัดตามเงา";
        if (needTwist) steps += " (บิดแนวตั้ง)";
        steps += " -> เชื่อมประกอบ";
        if (requiredOrnament != OrnamentPreset.None) steps += $" + ใส่ลาย {requiredOrnament}";
        if (requiredPaint != PaintPreset.RawMetal) steps += $" + พ่นสี {requiredPaint}";

        return $"<b>ใบสั่งงาน: {productTitle}</b> (ลูกค้า: {customerName})\n" +
               $"<b>[คู่มือเบิกเหล็ก]</b>\n{steelList}" +
               $"<b>[วิธีทำ]</b> {steps}\n" +
               $"ค่าจ้าง: {rewardMoney:N0} บาท";
    }
}