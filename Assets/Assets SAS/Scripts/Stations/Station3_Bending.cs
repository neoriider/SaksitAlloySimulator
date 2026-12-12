using UnityEngine;
using UnityEngine.UI;

public class Station3_Bending : WorkstationBase
{
    public Image bendingBarImage;
    public Slider bendCurveSlider;
    private bool isLoaded = false;

    public override void OnStationEnter()
    {
        isLoaded = false;
        if (bendCurveSlider != null) bendCurveSlider.value = 0f;
        if (bendingBarImage != null) bendingBarImage.gameObject.SetActive(false);
        NotifyWorkshop("เบิกคานบนขึ้นแท่นเพื่อดัดโค้ง/เข้ามุม");
    }

    public void LoadTopArchToBend()
    {
        var part = CraftInventory.Instance.GetPart(PartType.TopArchBar);
        if (part == null)
        {
            NotifyWorkshop("ยังไม่ได้เบิกเหล็กคานบนมาจากหน้า 1!");
            return;
        }
        if (part.isBent)
        {
            NotifyWorkshop("คานบนดัดขึ้นรูปเรียบร้อยแล้ว!");
            return;
        }

        isLoaded = true;
        if (bendingBarImage != null)
        {
            bendingBarImage.gameObject.SetActive(true);
            bendingBarImage.sprite = CraftInventory.Instance.rawBarSprite;
            bendingBarImage.color = CraftInventory.Instance.GetMaterialColor();
        }
        NotifyWorkshop("ลากแถบดัดเหล็กให้โค้ง/เข้ามุมตามแบบด้านบน!");
    }

    public void OnBendSliderChanged(float val)
    {
        if (!isLoaded) return;

        if (val >= 0.85f)
        {
            isLoaded = false;
            CraftInventory.Instance.MarkAsBent(PartType.TopArchBar);
            if (bendingBarImage != null)
                bendingBarImage.sprite = CraftInventory.Instance.bentArchSprite;
        }
    }
}