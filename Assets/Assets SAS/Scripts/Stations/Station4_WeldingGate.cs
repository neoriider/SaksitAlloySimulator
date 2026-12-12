using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class GateBlueprintSet
{
    public GameObject blueprintRoot;
    public Image slotSidePosts;
    public Image slotTopArch;
    public Image slotCrossBar;
    public Image slotVerticalBars;
    public Image slotMainDecor;
    public Image slotTopDecor;
}

public class Station4_WeldingGate : WorkstationBase
{
    [Header("3 Gate Blueprints (ด่าน 1, 2, 3)")]
    public GateBlueprintSet[] levelBlueprints;
    public Button proceedToPaintButton;

    private GateBlueprintSet ActiveSet => levelBlueprints[Mathf.Clamp(CraftInventory.Instance.currentLevel - 1, 0, levelBlueprints.Length - 1)];

    public override void OnStationEnter()
    {
        int activeIdx = Mathf.Clamp(CraftInventory.Instance.currentLevel - 1, 0, levelBlueprints.Length - 1);
        for (int i = 0; i < levelBlueprints.Length; i++)
        {
            if (levelBlueprints[i].blueprintRoot != null)
                levelBlueprints[i].blueprintRoot.SetActive(i == activeIdx);
        }
        RefreshGateVisuals();
        NotifyWorkshop("คลิกที่ช่องเงาบนพิมพ์เขียวเพื่อเชื่อมประกอบชิ้นส่วน");
    }

    public void WeldSidePosts()    => TryWeldPart(PartType.SidePost, ActiveSet.slotSidePosts, false, false);
    public void WeldTopArch()      => TryWeldPart(PartType.TopArchBar, ActiveSet.slotTopArch, false, true);
    public void WeldCrossBar()     => TryWeldPart(PartType.CrossBar, ActiveSet.slotCrossBar, true, false);
    public void WeldVerticalBars() => TryWeldPart(PartType.VerticalBars, ActiveSet.slotVerticalBars, true, false);
    public void WeldMainDecor()    => TryWeldPart(PartType.MainDecor, ActiveSet.slotMainDecor, false, false);
    public void WeldTopDecor()     => TryWeldPart(PartType.TopDecor, ActiveSet.slotTopDecor, false, false);

    private void TryWeldPart(PartType type, Image targetSlot, bool requireCut, bool requireBent)
    {
        var part = CraftInventory.Instance.GetPart(type);
        if (part == null)
        {
            NotifyWorkshop("ขาดชิ้นส่วนนี้! ย้อนกลับไปเบิกที่หน้า 1 ก่อน");
            return;
        }
        if (part.isAssembled) return;

        if (requireCut && !part.isCut)
        {
            NotifyWorkshop($"[{part.partName}] ยังไม่ได้ตัด! ย้อนกลับไปหน้า 2 เพื่อตัดก่อน");
            return;
        }
        if (requireBent && !part.isBent)
        {
            NotifyWorkshop($"[{part.partName}] ยังไม่ได้ดัดขึ้นรูป! ย้อนกลับไปหน้า 3 ก่อน");
            return;
        }

        part.isAssembled = true;
        if (targetSlot != null)
        {
            targetSlot.color = (type == PartType.MainDecor || type == PartType.TopDecor)
                ? Color.white
                : CraftInventory.Instance.GetMaterialColor();
        }

        CraftInventory.Instance.RefreshTrayUI();
        CheckComplete();
    }

    private void RefreshGateVisuals()
    {
        var set = ActiveSet;
        Color matColor = CraftInventory.Instance.GetMaterialColor();
        Color shadowColor = new Color(0f, 0f, 0f, 0.35f);

        UpdateSlot(PartType.SidePost, set.slotSidePosts, matColor, shadowColor);
        UpdateSlot(PartType.TopArchBar, set.slotTopArch, matColor, shadowColor);
        UpdateSlot(PartType.CrossBar, set.slotCrossBar, matColor, shadowColor);
        UpdateSlot(PartType.VerticalBars, set.slotVerticalBars, matColor, shadowColor);
        UpdateSlot(PartType.MainDecor, set.slotMainDecor, Color.white, shadowColor);
        UpdateSlot(PartType.TopDecor, set.slotTopDecor, Color.white, shadowColor);

        CheckComplete();
    }

    private void UpdateSlot(PartType type, Image slot, Color activeColor, Color shadowColor)
    {
        if (slot == null) return;
        var part = CraftInventory.Instance.GetPart(type);
        slot.color = (part != null && part.isAssembled) ? activeColor : shadowColor;
    }

    private void CheckComplete()
    {
        int weldedCount = CraftInventory.Instance.parts.FindAll(p => p.isAssembled).Count;
        bool isDone = weldedCount >= 6;
        if (proceedToPaintButton != null) proceedToPaintButton.interactable = isDone;
        if (isDone) NotifyWorkshop("เชื่อมประกอบประตูรั้วครบ 6 ส่วนแล้ว! ไปห้องพ่นสีได้เลย");
    }
}