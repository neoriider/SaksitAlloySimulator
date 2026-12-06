using UnityEngine;

public class CastingStation : Workstation
{
    [SerializeField] private OrnamentType selectedOrnament = OrnamentType.Swan;

    // เลือกลายแม่พิมพ์จากปุ่ม UI
    public void SetOrnament(int ornamentIndex)
    {
        selectedOrnament = (OrnamentType)ornamentIndex;
        Debug.Log($"เลือกแม่พิมพ์หล่อลาย: {selectedOrnament}");
    }

    public override bool ProcessWorkpiece(AlloyWorkpiece workpiece)
    {
        if (workpiece == null) return false;
        return workpiece.CastOrnament(selectedOrnament);
    }
}