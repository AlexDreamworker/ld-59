using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardLineDrawer : MonoBehaviour
{
    public CardBeatPoint[] beatPoints;
    public Color lineColor = Color.white;
    public float lineThickness = 4f;
    public RectTransform linesContainer;

    private List<GameObject> currentLines = new List<GameObject>();

    public void RedrawLines()
    {
        ClearLines();

        List<CardBeatPoint> activePoints = new List<CardBeatPoint>();
        foreach (var bp in beatPoints)
        {
            if (bp != null && bp.gameObject.activeSelf)
                activePoints.Add(bp);
        }
        if (activePoints.Count < 2) return;

        List<CardBeatPoint> ordered = new List<CardBeatPoint>();
        foreach (var bp in beatPoints)
        {
            if (bp != null && bp.gameObject.activeSelf)
                ordered.Add(bp);
        }

        for (int i = 0; i < ordered.Count; i++)
        {
            CardBeatPoint from = ordered[i];
            CardBeatPoint to = ordered[(i + 1) % ordered.Count];
            DrawLineBetween(from, to);
        }
    }

    private void DrawLineBetween(CardBeatPoint from, CardBeatPoint to)
    {
        Image fromImg = from.GetComponentInChildren<Image>();
        Image toImg = to.GetComponentInChildren<Image>();
        if (fromImg == null || toImg == null) return;

        RectTransform parentRect = linesContainer != null ? linesContainer : GetComponent<RectTransform>();
        
        Vector2 fromLocal = parentRect.InverseTransformPoint(fromImg.transform.position);
        Vector2 toLocal = parentRect.InverseTransformPoint(toImg.transform.position);

        GameObject lineObj = new GameObject("Line", typeof(Image));
        lineObj.transform.SetParent(parentRect, false);
        RectTransform lineRect = lineObj.GetComponent<RectTransform>();
        Image lineImg = lineObj.GetComponent<Image>();
        lineImg.color = lineColor;

        Vector2 diff = toLocal - fromLocal;
        float distance = diff.magnitude;
        float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

        lineRect.sizeDelta = new Vector2(distance, lineThickness);
        lineRect.pivot = new Vector2(0, 0.5f);
        lineRect.anchoredPosition = fromLocal;
        lineRect.localEulerAngles = new Vector3(0, 0, angle);

        currentLines.Add(lineObj);
    }

    private void ClearLines()
    {
        foreach (var line in currentLines)
        {
            if (line != null) Destroy(line);
        }
        currentLines.Clear();
    }
}