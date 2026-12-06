using UnityEngine;

// คลาสแม่ (Abstract) สำหรับสถานีทำงานทั้งหมดในโรงงาน
public abstract class Workstation : MonoBehaviour
{
    [Header("Station Settings")]
    [SerializeField] protected string stationName;

    public string StationName => stationName;

    // เมธอดหลักแบบ Abstract บังคับให้ทุกสถานีลูกต้องเขียนวิธีทำงานของตัวเอง (Polymorphism)
    public abstract bool ProcessWorkpiece(AlloyWorkpiece workpiece);
}