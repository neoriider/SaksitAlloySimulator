using UnityEngine;

public class PaintingStation : Workstation
{
    public PaintPreset selectedPaint = PaintPreset.RawMetal;

    public override void ProcessSteel(SteelPiece piece)
    {
        Debug.Log($"[ห้องพ่นสี] พ่นสี: {selectedPaint} เรียบร้อย");
    }

    public void SelectPaintPreset(int index)
    {
        selectedPaint = (PaintPreset)index;
        ProcessSteel(null);
    }
}