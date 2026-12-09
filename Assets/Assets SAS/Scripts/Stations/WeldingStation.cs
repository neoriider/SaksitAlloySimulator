using UnityEngine;

public class WeldingStation : Workstation
{
    public override void ProcessSteel(SteelPiece piece)
    {
        // โต๊ะเชื่อมจะใช้เช็กชิ้นงานทั้งหมดในคลังโต๊ะช่าง
        OpenStationPanel(true);
        Debug.Log("[โต๊ะเชื่อม] เปิดหน้าต่างประกอบจิ๊กซอว์เชื่อมชิ้นงาน");
    }
}