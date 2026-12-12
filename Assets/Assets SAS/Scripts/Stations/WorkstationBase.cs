using UnityEngine;

public abstract class WorkstationBase : MonoBehaviour
{
    [Header("Workstation OOP Base Info")]
    [SerializeField] protected string stationTitle;

    protected virtual void OnEnable()
    {
        OnStationEnter();
    }

    public abstract void OnStationEnter();

    protected void NotifyWorkshop(string message)
    {
        if (CraftInventory.Instance != null)
            CraftInventory.Instance.SetStatus($"[{stationTitle}] {message}");
    }
}