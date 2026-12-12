using UnityEngine;
using UnityEngine.UI;

public class Station2_Cutting : WorkstationBase
{
    public Image workbenchBarImage;
    public Slider cutPositionSlider;
    private PartType? activePart = null;

    public override void OnStationEnter()
    {
        activePart = null;
        if (workbenchBarImage != null) workbenchBarImage.gameObject.SetActive(false);
        NotifyWorkshop("เลือกชิ้นส่วนจากถาดเพื่อนำมาตัด");
    }

    public void LoadCrossBarToCut()     => LoadPart(PartType.CrossBar);
    public void LoadVerticalBarsToCut() => LoadPart(PartType.VerticalBars);

    private void LoadPart(PartType type)
    {
        var part = CraftInventory.Instance.GetPart(type);
        if (part == null)
        {
            NotifyWorkshop("ยังไม่ได้เบิกชิ้นส่วนนี้มาจากหน้า 1!");
            return;
        }
        if (part.isCut)
        {
            NotifyWorkshop("ชิ้นนี้ตัดเรียบร้อยแล้ว!");
            return;
        }

        activePart = type;
        if (workbenchBarImage != null)
        {
            workbenchBarImage.gameObject.SetActive(true);
            workbenchBarImage.sprite = CraftInventory.Instance.rawBarSprite;
            workbenchBarImage.color = CraftInventory.Instance.GetMaterialColor();
        }
        NotifyWorkshop($"เลื่อนใบเลื่อยให้ตรงขีดกลางแล้วกดตัด [{part.partName}]");
    }

    public void ExecuteCut()
    {
        if (activePart == null)
        {
            NotifyWorkshop("กรุณาเลือกเหล็กที่ต้องการตัดขึ้นแท่นก่อน!");
            return;
        }

        float accuracy = 1f - Mathf.Abs(cutPositionSlider.value - 0.5f) * 2f;
        if (accuracy >= 0.70f)
        {
            CraftInventory.Instance.MarkAsCut(activePart.Value);
            if (workbenchBarImage != null)
                workbenchBarImage.sprite = CraftInventory.Instance.cutBarsSprite;
            activePart = null;
        }
        else
        {
            NotifyWorkshop("ตำแหน่งตัดเบี้ยว! เลื่อนใบเลื่อยให้ใกล้ขีดกลางอีกนิด");
        }
    }
}