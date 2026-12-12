using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class FinishedGateSet
{
    public GameObject gateRoot;
    public Image[] metalLayers;
}

public class Station5_PaintDeliver : WorkstationBase
{
    [Header("3 Finished Gate Visuals (ด่าน 1, 2, 3)")]
    public FinishedGateSet[] levelGates;

    [Header("Deliver UI")]
    public TextMeshProUGUI summaryText;
    public TextMeshProUGUI nextButtonText;
    public GameObject completePopup;

    private FinishedGateSet ActiveGate => levelGates[Mathf.Clamp(CraftInventory.Instance.currentLevel - 1, 0, levelGates.Length - 1)];

    public override void OnStationEnter()
    {
        if (completePopup != null) completePopup.SetActive(false);

        int activeIdx = Mathf.Clamp(CraftInventory.Instance.currentLevel - 1, 0, levelGates.Length - 1);
        for (int i = 0; i < levelGates.Length; i++)
        {
            if (levelGates[i].gateRoot != null)
                levelGates[i].gateRoot.SetActive(i == activeIdx);
        }

        ApplyPaintColor(CraftInventory.Instance.GetMaterialColor());
        NotifyWorkshop("เลือกสีพ่นลงบนประตูแล้วกดส่งมอบงาน");
    }

    public void PaintRawMaterial() => ApplyPaintColor(CraftInventory.Instance.GetMaterialColor());
    public void PaintGold()        => ApplyPaintColor(new Color(0.95f, 0.78f, 0.25f));
    public void PaintMatteBlack()  => ApplyPaintColor(new Color(0.20f, 0.20f, 0.22f));
    public void PaintCopper()      => ApplyPaintColor(new Color(0.80f, 0.45f, 0.28f));

    private void ApplyPaintColor(Color color)
    {
        foreach (var layer in ActiveGate.metalLayers)
        {
            if (layer != null) layer.color = color;
        }
        NotifyWorkshop("พ่นสีลงบนประตูเรียบร้อย! พร้อมส่งมอบลูกค้า");
    }

    public void DeliverOrder()
    {
        if (completePopup != null) completePopup.SetActive(true);
        int lv = CraftInventory.Instance.currentLevel;

        if (summaryText != null)
            summaryText.text = $"ส่งมอบประตูรั้วด่านที่ {lv}/3 สำเร็จ!\nวัสดุที่ใช้: {CraftInventory.Instance.selectedMaterial}\nได้รับค่าจ้าง: +{lv * 2500} บาท";

        if (nextButtonText != null)
            nextButtonText.text = (lv < 3) ? $"รับงานด่านที่ {lv + 1}" : "เล่นครบ 3 ด่านแล้ว! (เริ่มใหม่)";
    }

    public void StartNextOrder()
    {
        CraftInventory.Instance.NextLevel();
    }
}