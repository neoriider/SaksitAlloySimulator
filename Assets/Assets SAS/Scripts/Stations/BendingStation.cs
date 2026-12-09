using UnityEngine;

public class BendingStation : Workstation
{
    private SteelPiece activePiece;

    public override void ProcessSteel(SteelPiece piece)
    {
        if (piece == null) return;
        activePiece = piece;
        OpenStationPanel(true); // เปิดมินิเกมลากจุด 1 -> 2 -> 3
        Debug.Log($"[เครื่องดัด] นำ {piece.GetDisplayName()} เข้าเครื่องดัดแล้ว");
    }

    // เรียกเมื่อลากผ่านจุด 1->2->3 ครบแล้ว
    public void CompleteBend(bool didTwist, float bendAccuracy)
    {
        if (activePiece == null) return;
        activePiece.isBent = true;
        activePiece.isTwisted = didTwist;
        activePiece.accuracy = (activePiece.accuracy + bendAccuracy) / 2f;
        OpenStationPanel(false);
        Debug.Log($"[เครื่องดัด] ดัดโค้งสำเร็จ! (บิดแนวตั้ง: {didTwist})");
    }
}