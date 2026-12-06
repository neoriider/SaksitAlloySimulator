using UnityEngine;

public class WeldingStation : Workstation
{
    public override bool ProcessWorkpiece(AlloyWorkpiece workpiece)
    {
        if (workpiece == null) return false;
        return workpiece.WeldParts();
    }
}