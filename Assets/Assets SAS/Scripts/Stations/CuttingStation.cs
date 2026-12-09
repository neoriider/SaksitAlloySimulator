using UnityEngine;

public class CuttingStation : Workstation
{
    private SteelPiece activePiece;

    public override void ProcessSteel(SteelPiece piece)
    {
        if (piece == null) return;
        activePiece = piece;
        OpenStationPanel(true); // เปิดมินิเกมเลื่อนเหล็กตรงเส้นประ
        Debug.Log($"[แท่นตัด] นำ {piece.GetDisplayName()} เข้าแท่นตัดแล้ว");
    }

    // เรียกเมื่อผู้เล่นกดสับใบมีดตัดในมินิเกม (ส่งค่าความแม่นยำ 0.0 - 1.0 มา)
    public void CompleteCut(float cutAccuracy)
    {
        if (activePiece == null) return;
        activePiece.isCut = true;
        activePiece.accuracy = (activePiece.accuracy + cutAccuracy) / 2f;
        OpenStationPanel(false);
        Debug.Log($"[แท่นตัด] ตัดสำเร็จ! ความแม่นยำ: {cutAccuracy * 100:F0}%");
    }
}