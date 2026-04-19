using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public Image ImageBackground;
    public GameObject ContainerVisual;
    
    public CardBeatPoint[] CardBeatPointViews;

    public PatternData PatternData;

    public bool IsInSlot;
    
    [HideInInspector] public int CurrentSlotIndex = -1;
    
    private Button _button;
    
    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(CardClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(CardClicked);
    }

    public void SetPatternData(PatternData patternData)
    {
        PatternData = patternData;
        
        SetRhythmFromPattern();
    }

    public void SetIsInSlotState(bool isInSlot)
    {
        IsInSlot = isInSlot;
    }
    
    private void CardClicked()
    {
        GameController.I.Deck.OnCardClicked(this);
    }
    
    public void SetSlotIndex(int index)
    {
        CurrentSlotIndex = index;
    }

    private void SetRhythmFromPattern()
    {
        if (CardBeatPointViews == null)
        {
            Debug.LogError("Card Card BeatPointViews is null!");
            return;
        }
    
        int steps = Mathf.Min(PatternData.Rhythm.Length, CardBeatPointViews.Length);
        for (int i = 0; i < steps; i++)
        {
            bool active = PatternData.Rhythm[i] == '1';
            if (CardBeatPointViews[i] != null)
                CardBeatPointViews[i].gameObject.SetActive(active);
        }
    
        for (int i = steps; i < CardBeatPointViews.Length; i++)
        {
            if (CardBeatPointViews[i] != null)
                CardBeatPointViews[i].gameObject.SetActive(false);
        }
        
        CardLineDrawer lineDrawer = GetComponent<CardLineDrawer>();
        if (lineDrawer != null) lineDrawer.RedrawLines();
    }

    public void Colorize(Color color)
    {
        foreach (var point in CardBeatPointViews)
        {
            point.SetColor(color);
        }
    }
    
    public Image rotationIndicator;

    public void ShowRotationIndicator(bool show)
    {
        if (rotationIndicator != null)
            rotationIndicator.gameObject.SetActive(show);
    }

    public void SetRotationAngle(int stepIndex) // stepIndex от 0 до 15
    {
        if (rotationIndicator == null) return;
        float angle = stepIndex * 22.5f; // 360 / 16
        rotationIndicator.rectTransform.localEulerAngles = new Vector3(0, 0, -angle); // минус для вращения по часовой
    }
}
