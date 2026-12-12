using UnityEngine;

public class Station1_MaterialPick : WorkstationBase
{
    public override void OnStationEnter()
    {
        NotifyWorkshop("เลือกเกรดโลหะและเบิกชิ้นส่วนตามออเดอร์");
    }

    public void SelectMaterial(int gradeIndex)
    {
        CraftInventory.Instance.selectedMaterial = (MaterialGrade)gradeIndex;
        CraftInventory.Instance.RefreshTrayUI();
        NotifyWorkshop($"เลือกวัสดุ: {(MaterialGrade)gradeIndex}");
    }

    public void PickSidePosts()    => CraftInventory.Instance.AddPart(PartType.SidePost);
    public void PickCrossBar()     => CraftInventory.Instance.AddPart(PartType.CrossBar);
    public void PickTopArchBar()   => CraftInventory.Instance.AddPart(PartType.TopArchBar);
    public void PickVerticalBars() => CraftInventory.Instance.AddPart(PartType.VerticalBars);
    public void PickMainDecor()    => CraftInventory.Instance.AddPart(PartType.MainDecor);
    public void PickTopDecor()     => CraftInventory.Instance.AddPart(PartType.TopDecor);
}