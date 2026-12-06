using UnityEngine;

public class CuttingStation : Workstation
{
    [Range(0.5f, 1f)]
    [SerializeField] private float defaultAccuracy = 0.95f;

    public override bool ProcessWorkpiece(AlloyWorkpiece workpiece)
    {
        if (workpiece == null) return false;
        // อนาคตสามารถส่งค่าความแม่นยำจากมินิเกมแถบเลื่อนเข้ามาแทน defaultAccuracy ได้
        return workpiece.CutMetal(defaultAccuracy);
    }
}