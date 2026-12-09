using UnityEngine;

public abstract class Workstation : MonoBehaviour
{
    [Header("Station Info")]
    public string stationName;
    [SerializeField] protected GameObject minigamePanel; // หน้าต่างมินิเกมของสถานีนี้ (ถ้ามี)

    // Polymorphism: ทุกสถานีต้องเขียนทับ (override) วิธีการแปรรูปท่อนเหล็กของตัวเอง
    public abstract void ProcessSteel(SteelPiece piece);

    // เปิด/ปิดหน้าต่างมินิเกม
    public virtual void OpenStationPanel(bool isOpen)
    {
        if (minigamePanel != null)
        {
            minigamePanel.SetActive(isOpen);
        }
    }
}