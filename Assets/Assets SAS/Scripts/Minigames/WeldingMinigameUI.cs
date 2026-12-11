using UnityEngine;
using System.Collections;

public class WeldingMinigameUI : MonoBehaviour
{
    [Header("System References")]
    public PageManager pageManager;

    [Header("Jigsaw Pieces (ชิ้นส่วนที่ต้องลากแปะ 3 ชิ้น)")]
    public DraggableJigsawPiece[] pieces;

    private bool isWeldingDone = false;

    private void OnEnable()
    {
        isWeldingDone = false;
        foreach (var piece in pieces)
        {
            if (piece != null)
            {
                piece.onSnapped = CheckAllSnapped;
            }
        }
    }

    private void CheckAllSnapped()
    {
        if (isWeldingDone) return;

        foreach (var piece in pieces)
        {
            if (piece != null && !piece.isSnapped) return;
        }

        // ถ้าแปะครบทุกชิ้นแล้ว
        isWeldingDone = true;
        StartCoroutine(GoToPage5());
    }

    private IEnumerator GoToPage5()
    {
        yield return new WaitForSeconds(0.6f);
        if (pageManager != null)
        {
            pageManager.SendMessage("ShowPage", 5, SendMessageOptions.DontRequireReceiver);
        }
    }
}