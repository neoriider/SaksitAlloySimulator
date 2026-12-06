using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private AlloyWorkpiece currentWorkpiece;
    [SerializeField] private List<Workstation> allStations; // เก็บสถานีทั้งหมดในรูปแบบ Polymorphism

    [Header("Game State")]
    private Queue<CustomerOrder> orderQueue = new Queue<CustomerOrder>(); // Data Structure: Queue
    public int PlayerMoney { get; private set; } = 5000;
    public int CompletedOrders { get; private set; } = 0;
    public int TargetOrdersToWin { get; private set; } = 5;
    public bool IsGameOver { get; private set; } = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        GenerateDailyOrders();
        StartNextOrder();
    }

    // สร้างคิวออเดอร์ลูกค้า 5 ราย (FIFO)
    private void GenerateDailyOrders()
    {
        orderQueue.Clear();
        orderQueue.Enqueue(new CustomerOrder("คุณสมชาย", ProductType.Gate, OrnamentType.Swan, true, PaintColor.BlackGold, 4500));
        orderQueue.Enqueue(new CustomerOrder("เจ๊ณี ร้านทอง", ProductType.Window, OrnamentType.Dragon, true, PaintColor.WhiteGold, 3500));
        orderQueue.Enqueue(new CustomerOrder("ช่างศักดิ์ (รับเหมา)", ProductType.Fence, OrnamentType.ThaiPattern, false, PaintColor.RawMetal, 2500));
        orderQueue.Enqueue(new CustomerOrder("เสี่ยวิชัย", ProductType.Gate, OrnamentType.Dragon, true, PaintColor.MatteBlack, 5500));
        orderQueue.Enqueue(new CustomerOrder("คุณนายดวงใจ", ProductType.Fence, OrnamentType.Swan, true, PaintColor.BlackGold, 4000));
    }

    public CustomerOrder GetCurrentOrder()
    {
        return orderQueue.Count > 0 ? orderQueue.Peek() : null;
    }

    public int RemainingOrdersCount => orderQueue.Count;

    // เริ่มงานชิ้นใหม่ตามประเภทที่ผู้เล่นเลือก (0=Gate, 1=Fence, 2=Window)
    public void SelectProductBase(int typeIndex)
    {
        if (IsGameOver) return;
        currentWorkpiece.StartNewWorkpiece((ProductType)typeIndex);
    }

    // สั่งให้สถานีทำงานผ่านคลาสแม่ Workstation (Polymorphism)
    public void UseStation(Workstation station)
    {
        if (IsGameOver || currentWorkpiece == null) return;
        station.ProcessWorkpiece(currentWorkpiece);
    }

    // กดปุ่ม Undo เพื่อดึงสถานะก่อนหน้าออกจาก Stack
    public void UndoWorkpieceStep()
    {
        if (IsGameOver || currentWorkpiece == null) return;
        currentWorkpiece.UndoLastStep();
    }

    // กดปุ่มส่งมอบงานให้ลูกค้าคนปัจจุบัน
    public void SubmitCurrentWorkpiece()
    {
        if (IsGameOver || orderQueue.Count == 0) return;

        CustomerOrder currentOrder = orderQueue.Dequeue(); // ดึงลูกค้าคนแรกออกจากคิว
        float accuracy = currentOrder.EvaluateWorkpiece(currentWorkpiece);

        int earnedMoney = Mathf.RoundToInt(currentOrder.rewardMoney * accuracy);
        int materialCost = 1000; // ต้นทุนค่าเหล็กและแก๊สเชื่อมต่อรอบ
        PlayerMoney += (earnedMoney - materialCost);

        if (accuracy >= 0.5f)
        {
            CompletedOrders++;
            Debug.Log($"[ส่งงานสำเร็จ!] ความตรงสเปก {accuracy * 100:F0}% | ได้รับเงิน {earnedMoney} บาท (หักต้นทุน {materialCost}) | เงินคงเหลือ: {PlayerMoney}");
        }
        else
        {
            Debug.LogWarning($"[ลูกค้าตีกลับ!] งานผิดสเปกเยอะเกินไป ({accuracy * 100:F0}%) ขาดทุนค่าของ! | เงินคงเหลือ: {PlayerMoney}");
        }

        CheckWinLoseCondition();

        if (!IsGameOver)
        {
            StartNextOrder();
        }
    }

    private void StartNextOrder()
    {
        CustomerOrder next = GetCurrentOrder();
        if (next != null)
        {
            currentWorkpiece.StartNewWorkpiece(ProductType.Gate); // ตั้งค่าเริ่มต้นรอผู้เล่นเลือก
            Debug.Log($"=== ออเดอร์ถัดไป (เหลือ {orderQueue.Count} คิว) ===\n{next.GetOrderDescription()}");
        }
    }

    private void CheckWinLoseCondition()
    {
        if (PlayerMoney <= 0)
        {
            IsGameOver = true;
            Debug.LogError("GAME OVER! โรงงานล้มละลาย เงินทุนหมดแล้ว");
        }
        else if (orderQueue.Count == 0)
        {
            IsGameOver = true;
            Debug.Log($"VICTORY! เคลียร์ออเดอร์ครบทุกคิวแล้ว กำไรสุทธิ: {PlayerMoney} บาท");
        }
    }
}