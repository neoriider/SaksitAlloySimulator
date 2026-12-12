using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MaterialGrade { Stainless, BlackSteel, BronzeAlloy }
public enum PartType
{
    SidePost,       // 1. เสาตั้งหลัก 2 ซี่ (ไม่ต้องตัด ไม่ต้องดัด)
    CrossBar,       // 2. คานขวาง (ต้องผ่านการตัด)
    TopArchBar,     // 3. คานบนสุด / โครงจั่ว (ต้องผ่านการดัดขึ้นรูป)
    VerticalBars,   // 4. ซี่ลูกกรง 4 ซี่ (ต้องผ่านการตัด)
    MainDecor,      // 5. ลายตกแต่งหลักตรงกลาง (ด่าน 1: ดอกไม้, ด่าน 2: ห่วงวงรี, ด่าน 3: เพชรซ้อน)
    TopDecor        // 6. ลายตกแต่งส่วนบน (ด่าน 1: ข้าวหลามตัด, ด่าน 2: ยอดศรแหลม, ด่าน 3: ราวศรเรียง)
}

[System.Serializable]
public class WorkshopPart
{
    public PartType type;
    public string partName;
    public bool isCut;
    public bool isBent;
    public bool isAssembled;
}

public class CraftInventory : MonoBehaviour
{
    public static CraftInventory Instance;

    [Header("Level & Order Progression (1 - 3)")]
    public int currentLevel = 1;
    public MaterialGrade selectedMaterial = MaterialGrade.Stainless;
    public TextMeshProUGUI orderHeaderText; // โชว์ชื่อด่านและสเปกออเดอร์ด้านบนจอ

    [Header("Parts In Workshop Tray")]
    public List<WorkshopPart> parts = new List<WorkshopPart>();

    [Header("Persistent Tray UI (Bottom Bar)")]
    public Transform trayContainer;
    public GameObject trayItemPrefab;
    public TextMeshProUGUI statusText;

    [Header("Part Sprites (State Visuals)")]
    public Sprite rawBarSprite;           // แท่งเหล็กตรงยังไม่ตัด/ดัด
    public Sprite cutBarsSprite;          // เหล็กที่ตัดแบ่งท่อนแล้ว
    public Sprite bentArchSprite;         // คานที่ดัดโค้ง/จั่วแล้ว
    public Sprite[] mainDecorSprites;     // ใส่รูป 3 แบบตามด่าน: [0]ดอกไม้, [1]ห่วงวงรี, [2]เพชรซ้อน
    public Sprite[] topDecorSprites;      // ใส่รูป 3 แบบตามด่าน: [0]ข้าวหลามตัด, [1]ยอดศร, [2]ราวศรบน

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateOrderHeader();
    }

    public void UpdateOrderHeader()
    {
        if (orderHeaderText == null) return;
        switch (currentLevel)
        {
            case 1:
                orderHeaderText.text = "ด่าน 1/3: ประตูสแตนเลสซุ้มโค้งลายดอกไม้ (4 ซี่)";
                break;
            case 2:
                orderHeaderText.text = "ด่าน 2/3: ประตูรั้วโค้งกลางยอดปลายศร & ห่วงวงรี";
                break;
            case 3:
                orderHeaderText.text = "ด่าน 3/3: ประตูโมเดิร์นจั่วเพชรซ้อน & ราวศรบน";
                break;
        }
    }

    public string GetPartDisplayName(PartType type)
    {
        switch (type)
        {
            case PartType.SidePost:     return "เสาตั้งหลัก (2 ซี่)";
            case PartType.CrossBar:     return "คานขวาง (ต้องตัด)";
            case PartType.TopArchBar:   return currentLevel == 3 ? "โครงจั่วเพชร (ต้องดัดมุม)" : "คานโค้งบน (ต้องดัดโค้ง)";
            case PartType.VerticalBars: return "ซี่ลูกกรง 4 ซี่ (ต้องตัด)";
            case PartType.MainDecor:    return currentLevel == 1 ? "ลายดอกไม้กลาง" : (currentLevel == 2 ? "แถบห่วงวงรี" : "ลายเพชรซ้อน");
            case PartType.TopDecor:     return currentLevel == 1 ? "ลายข้าวหลามตัด" : (currentLevel == 2 ? "ยอดปลายศร" : "ราวศรเรียงบน");
            default: return type.ToString();
        }
    }

    public Color GetMaterialColor()
    {
        switch (selectedMaterial)
        {
            case MaterialGrade.Stainless:   return new Color(0.88f, 0.90f, 0.93f); // เงินสแตนเลส
            case MaterialGrade.BlackSteel:  return new Color(0.30f, 0.32f, 0.35f); // เหล็กดำ
            case MaterialGrade.BronzeAlloy: return new Color(0.85f, 0.65f, 0.35f); // ทองแดงอัลลอย
            default: return Color.white;
        }
    }

    public void NextLevel()
    {
        currentLevel++;
        if (currentLevel > 3) currentLevel = 1;
        parts.Clear();
        UpdateOrderHeader();
        RefreshTrayUI();
        SetStatus($"เริ่มออเดอร์ใหม่! ด่านที่ {currentLevel}/3");
    }

    public void AddPart(PartType type)
    {
        string name = GetPartDisplayName(type);
        if (parts.Exists(p => p.type == type))
        {
            SetStatus($"มี [{name}] อยู่ในถาดชิ้นงานแล้ว!");
            return;
        }

        parts.Add(new WorkshopPart
        {
            type = type,
            partName = name,
            isCut = false,
            isBent = false,
            isAssembled = false
        });

        SetStatus($"เบิก [{name}] ลงถาดชิ้นงานแล้ว");
        RefreshTrayUI();
    }

    public WorkshopPart GetPart(PartType type) => parts.Find(p => p.type == type);

    public void MarkAsCut(PartType type)
    {
        var p = GetPart(type);
        if (p != null)
        {
            p.isCut = true;
            SetStatus($"ตัด [{p.partName}] เรียบร้อย! ส่งต่อไปประกอบได้");
            RefreshTrayUI();
        }
    }

    public void MarkAsBent(PartType type)
    {
        var p = GetPart(type);
        if (p != null)
        {
            p.isBent = true;
            SetStatus($"ดัดขึ้นรูป [{p.partName}] เรียบร้อย! ส่งต่อไปประกอบได้");
            RefreshTrayUI();
        }
    }

    public void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }

    public void RefreshTrayUI()
    {
        if (trayContainer == null || trayItemPrefab == null) return;

        foreach (Transform child in trayContainer)
            Destroy(child.gameObject);

        foreach (var part in parts)
        {
            if (part.isAssembled) continue;

            GameObject item = Instantiate(trayItemPrefab, trayContainer);
            Image icon = item.GetComponentInChildren<Image>();
            TextMeshProUGUI label = item.GetComponentInChildren<TextMeshProUGUI>();

            if (icon != null)
            {
                icon.sprite = GetSpriteForPart(part);
                icon.color = (part.type == PartType.MainDecor || part.type == PartType.TopDecor)
                    ? Color.white
                    : GetMaterialColor();
            }

            if (label != null)
            {
                string stateTag = part.isBent ? " (ดัดแล้ว)" : (part.isCut ? " (ตัดแล้ว)" : "");
                label.text = part.partName + stateTag;
            }
        }
    }

    public Sprite GetSpriteForPart(WorkshopPart part)
    {
        int idx = Mathf.Clamp(currentLevel - 1, 0, 2);
        if (part.type == PartType.MainDecor && mainDecorSprites != null && mainDecorSprites.Length > idx)
            return mainDecorSprites[idx];
        if (part.type == PartType.TopDecor && topDecorSprites != null && topDecorSprites.Length > idx)
            return topDecorSprites[idx];
        if (part.isBent) return bentArchSprite;
        if (part.isCut) return cutBarsSprite;
        return rawBarSprite;
    }
}