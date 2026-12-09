using UnityEngine;

public class PageManager : MonoBehaviour
{
    [Header("ลาก Page1 ถึง Page5 มาใส่ตามลำดับ")]
    [SerializeField] private GameObject[] pages;

    private void Start()
    {
        ShowPage(0); // เริ่มเกมเปิดหน้า 1 (เบิกเหล็ก) เสมอ
    }

    // ผูกกับปุ่ม Next / Back หรือแถบเมนูด้านล่าง (0 = หน้า1, 1 = หน้า2, ..., 4 = หน้า5)
    public void ShowPage(int pageIndex)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
            {
                pages[i].SetActive(i == pageIndex); // เปิดเฉพาะหน้าที่เลือก ปิดหน้าอื่นทั้งหมด
            }
        }
    }
}