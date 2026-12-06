using UnityEngine;

public class BendingStation : Workstation
{
    [Range(0.5f, 1f)]
    [SerializeField] private float defaultAccuracy = 0.95f;

    public override bool ProcessWorkpiece(AlloyWorkpiece workpiece)
    {
        if (workpiece == null) return false;
        return workpiece.BendMetal(defaultAccuracy);
    }
}