using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Stations (Polymorphism)")]
    public CuttingStation cuttingStation;
    public BendingStation bendingStation;
    public WeldingStation weldingStation;
    public CastingStation castingStation;
    public PaintingStation paintingStation;

    [Header("Workshop Inventory & Data Structures")]
    private Queue<BlueprintOrder> orderQueue = new Queue<BlueprintOrder>(); // Data Structure 1: Queue
    private Stack<SteelPiece> workbenchStack = new Stack<SteelPiece>();     // Data Structure 2: Stack (หยิบเข้า-ดึงออก)
    
    public int SelectedPieceIndex { get; private set; } = 0; // ชิ้นเหล็กที่ผู้เล่นกำลังเลือกทำอยู่
    public bool IsWelded { get; set; } = false;
    public int PlayerMoney { get; private set; } = 5000;
    public bool IsGameOver { get; private set; } = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        GenerateProgressiveOrders();
        StartNextOrder();
    }

    // สร้างคิวออเดอร์ 4 ระดับ (ง่าย -> ยาก ตามที่ออกแบบไว้)
    private void GenerateProgressiveOrders()
    {
        orderQueue.Clear();

        // คิวที่ 1 (ง่ายสุด): หยิบเหล็ก -> ตัด -> เชื่อม (ยังไม่ดัด ไม่ทำสี)
        BlueprintOrder o1 = new BlueprintOrder
        {
            customerName = "ลุงมั่น (งานซ่อมรั้ว)",
            productTitle = "โครงเหล็กกันตกพื้นฐาน",
            needCut = true, needBend = false, needTwist = false,
            requiredOrnament = OrnamentPreset.None,
            requiredPaint = PaintPreset.RawMetal,
            rewardMoney = 2000
        };
        o1.requiredSteels.Add(new SteelPiece(SteelShape.Round, SteelSize.S));
        o1.requiredSteels.Add(new SteelPiece(SteelShape.Square, SteelSize.M));
        orderQueue.Enqueue(o1);

        // คิวที่ 2 (เริ่มมีดัดโค้ง + หล่อลายพรีเซ็ต)
        BlueprintOrder o2 = new BlueprintOrder
        {
            customerName = "เจ๊ณี ร้านทอง",
            productTitle = "เหล็กดัดหน้าต่างลายหงส์",
            needCut = true, needBend = true, needTwist = false,
            requiredOrnament = OrnamentPreset.Swan,
            requiredPaint = PaintPreset.RawMetal,
            rewardMoney = 3500
        };
        o2.requiredSteels.Add(new SteelPiece(SteelShape.Round, SteelSize.M));
        o2.requiredSteels.Add(new SteelPiece(SteelShape.Round, SteelSize.S));
        orderQueue.Enqueue(o2);

        // คิวที่ 3 (เพิ่มเหล็กสี่เหลี่ยมบิดแนวตั้ง + พ่นสี)
        BlueprintOrder o3 = new BlueprintOrder
        {
            customerName = "คุณสมชาย",
            productTitle = "แผงรั้วอัลลอยลายไทย",
            needCut = true, needBend = true, needTwist = true,
            requiredOrnament = OrnamentPreset.ThaiPattern,
            requiredPaint = PaintPreset.BlackGold,
            rewardMoney = 4500
        };
        o3.requiredSteels.Add(new SteelPiece(SteelShape.Square, SteelSize.L));
        o3.requiredSteels.Add(new SteelPiece(SteelShape.Round, SteelSize.M));
        orderQueue.Enqueue(o3);

        // คิวที่ 4 (งานใหญ่ครบทุกขั้นตอน)
        BlueprintOrder o4 = new BlueprintOrder
        {
            customerName = "เสี่ยวิชัย",
            productTitle = "ประตูรั้วอัลลอยมังกรคู่",
            needCut = true, needBend = true, needTwist = true,
            requiredOrnament = OrnamentPreset.Dragon,
            requiredPaint = PaintPreset.WhiteGold,
            rewardMoney = 6000
        };
        o4.requiredSteels.Add(new SteelPiece(SteelShape.Square, SteelSize.L));
        o4.requiredSteels.Add(new SteelPiece(SteelShape.Square, SteelSize.M));
        o4.requiredSteels.Add(new SteelPiece(SteelShape.Round, SteelSize.L));
        orderQueue.Enqueue(o4);
    }

    public BlueprintOrder GetCurrentOrder() => orderQueue.Count > 0 ? orderQueue.Peek() : null;
    public int RemainingOrdersCount => orderQueue.Count;
    public List<SteelPiece> GetWorkbenchPieces() => new List<SteelPiece>(workbenchStack);

    // 1. เบิกเหล็กจากคลัง 6 ชนิด (0-2 = Round S,M,L | 3-5 = Square S,M,L)
    public void PickSteelBar(int presetIndex)
    {
        if (IsGameOver) return;
        SteelShape shape = presetIndex < 3 ? SteelShape.Round : SteelShape.Square;
        SteelSize size = (SteelSize)(presetIndex % 3);

        SteelPiece newPiece = new SteelPiece(shape, size);
        workbenchStack.Push(newPiece); // Push ลง Stack
        SelectedPieceIndex = 0; // ชิ้นบนสุดของ Stack คือ Index 0
        Debug.Log($"เบิกเหล็ก: {newPiece.GetDisplayName()} วางบนโต๊ะ (รวม {workbenchStack.Count} เส้น)");
    }

    // 2. กด Undo (Pop เหล็กเส้นล่าสุดออกจาก Stack)
    public void UndoLastSteel()
    {
        if (workbenchStack.Count > 0)
        {
            SteelPiece removed = workbenchStack.Pop();
            Debug.Log($"[Undo] เก็บ {removed.GetDisplayName()} คืนคลังแล้ว");
        }
    }

    // เลือกท่อนเหล็กบนโต๊ะเพื่อส่งเข้าสถานีแปรรูป
    public void SelectNextPieceOnBench()
    {
        if (workbenchStack.Count == 0) return;
        SelectedPieceIndex = (SelectedPieceIndex + 1) % workbenchStack.Count;
    }

    public SteelPiece GetActiveSteelPiece()
    {
        var list = GetWorkbenchPieces();
        if (list.Count == 0) return null;
        if (SelectedPieceIndex >= list.Count) SelectedPieceIndex = 0;
        return list[SelectedPieceIndex];
    }

    // 3. ส่งท่อนเหล็กที่เลือกเข้าสถานีผ่าน Polymorphism
    public void SendToStation(Workstation station)
    {
        if (IsGameOver) return;
        if (station is WeldingStation || station is CastingStation || station is PaintingStation)
        {
            station.ProcessSteel(null);
            return;
        }

        SteelPiece active = GetActiveSteelPiece();
        if (active == null)
        {
            Debug.LogWarning("กรุณาเบิกเหล็กจากคลังมาวางบนโต๊ะก่อน!");
            return;
        }
        station.ProcessSteel(active);
    }

    // 4. ตรวจรับงานและส่งมอบลูกค้า
    public void SubmitOrder()
    {
        if (IsGameOver || orderQueue.Count == 0) return;

        BlueprintOrder order = orderQueue.Dequeue();
        var playerPieces = GetWorkbenchPieces();

        if (!IsWelded || playerPieces.Count == 0)
        {
            Debug.LogWarning("ส่งงานไม่ผ่าน! ยังไม่ได้เชื่อมประกอบชิ้นงานเลย");
            PlayerMoney -= 500;
            CheckEndGame();
            if (!IsGameOver) StartNextOrder();
            return;
        }

        float score = 1.0f;

        // เช็กจำนวนและชนิดเหล็กเทียบกับคู่มือ
        if (playerPieces.Count != order.requiredSteels.Count) score -= 0.3f;

        // เช็กขั้นตอนการแปรรูป (ตัด / ดัด / บิด)
        foreach (var p in playerPieces)
        {
            if (order.needCut && !p.isCut) score -= 0.2f;
            if (order.needBend && !p.isBent) score -= 0.2f;
            if (order.needTwist && p.shape == SteelShape.Square && !p.isTwisted) score -= 0.15f;
            score *= p.accuracy;
        }

        // เช็กลายหล่อและสีพรีเซ็ต
        if (castingStation.selectedOrnament != order.requiredOrnament) score -= 0.2f;
        if (paintingStation.selectedPaint != order.requiredPaint) score -= 0.2f;

        score = Mathf.Clamp01(score);
        int earned = Mathf.RoundToInt(order.rewardMoney * score);
        int cost = playerPieces.Count * 250; // ต้นทุนตามจำนวนเส้นเหล็กที่ใช้จริง
        PlayerMoney += (earned - cost);

        Debug.Log($"[ส่งมอบงาน {order.productTitle}] ความถูกต้อง {score * 100:F0}% | ได้รับ {earned} บาท (ต้นทุน {cost}) | คงเหลือ {PlayerMoney}");

        CheckEndGame();
        if (!IsGameOver) StartNextOrder();
    }

    private void StartNextOrder()
    {
        workbenchStack.Clear();
        IsWelded = false;
        SelectedPieceIndex = 0;
        if (castingStation != null) castingStation.selectedOrnament = OrnamentPreset.None;
        if (paintingStation != null) paintingStation.selectedPaint = PaintPreset.RawMetal;
    }

    private void CheckEndGame()
    {
        if (PlayerMoney <= 0)
        {
            IsGameOver = true;
            Debug.LogError("GAME OVER! เงินทุนหมดแล้ว");
        }
        else if (orderQueue.Count == 0)
        {
            IsGameOver = true;
            Debug.Log($"VICTORY! เคลียร์งานครบทุกคิว กำไรสุทธิ {PlayerMoney} บาท");
        }
    }
}