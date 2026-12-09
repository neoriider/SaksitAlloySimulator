using UnityEngine;

public class CastingStation : Workstation
{
    public OrnamentPreset selectedOrnament = OrnamentPreset.None;

    public override void ProcessSteel(SteelPiece piece)
    {
        Debug.Log($"[เตาหล่อ] หล่อลายพรีเซ็ต: {selectedOrnament} เรียบร้อย");
    }

    public void SelectOrnamentPreset(int index)
    {
        selectedOrnament = (OrnamentPreset)index;
        ProcessSteel(null);
    }
}