using UnityEngine;

public class PaintingStation : Workstation
{
    [SerializeField] private PaintColor selectedColor = PaintColor.MatteBlack;

    // เลือกสีพ่นจากปุ่ม UI
    public void SetPaintColor(int colorIndex)
    {
        selectedColor = (PaintColor)colorIndex;
        Debug.Log($"เลือกสีพ่น: {selectedColor}");
    }

    public override bool ProcessWorkpiece(AlloyWorkpiece workpiece)
    {
        if (workpiece == null) return false;
        return workpiece.PaintProduct(selectedColor);
    }
}