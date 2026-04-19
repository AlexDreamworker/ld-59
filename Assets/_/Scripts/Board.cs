using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Board : MonoBehaviour
{
    public GameObject View;
    
    [Space]
    public HorizontalLayoutGroup HorizontalLayout;
    
    public List<Slot> Slots;
    
    public TapeData CurrentTape;

    public Slot CurrentSlot;
    
    private Card[] _slotCards;
    
    private void Awake()
    {
        _slotCards = new Card[Slots.Count];
    }
    
    public void LoadData(TapeData tapeData)
    {
        CurrentTape = tapeData;
        UpdateAllSlots();
    
        for (int i = 0; i < tapeData.Samples.Count; i++)
        {
            Slots[i].SetSample(tapeData.Samples[i]);
            Slots[i].SetImageColor(GameController.I.Configs.GetColorForSampleType(tapeData.Samples[i].Type));
        }
    }

    public RectTransform GetActiveSlotRectTransform()
    {
        return CurrentSlot != null 
            ? CurrentSlot.GetComponent<RectTransform>() 
            : null;
    }

    private void UpdateAllSlots()
    {
        for (int i = 0; i < CurrentTape.Samples.Count; i++)
        {
            Slots[i].gameObject.SetActive(true);
            
            Slots[i].SetIndicatorState(false);
        }
        
        DisableExtraSlots(CurrentTape.Samples.Count);
    }
    
    private void DisableExtraSlots(int activeCount)
    {
        for (int i = activeCount; i < Slots.Count; i++)
        {
            if (Slots[i] != null)
            {
                Slots[i].gameObject.SetActive(false);
            }
        }
    }

    private void SetCurrentSlot(Slot currentSlot)
    {
        DisableAllSlotIndicators();
        
        CurrentSlot = currentSlot;
        CurrentSlot.SetIndicatorState(true);
    }

    public void DisableAllSlotIndicators()
    {
        foreach (var slot in Slots)
        {
            slot.SetIndicatorState(false);
        }

        CurrentSlot = null;
    }

    public void OnSlotClicked(Slot slot)
    {
        SetCurrentSlot(slot);
    }
    
    public void PlaceCard(Card card, Slot slot)
    {
        int index = Slots.IndexOf(slot);
        
        if (index == -1) 
            return;
        
        if (_slotCards[index] != null)
            RemoveCard(slot, true);
        
        _slotCards[index] = card;
        card.SetIsInSlotState(true);
        card.CurrentSlotIndex = index;
    }
    
    public void RemoveCard(Slot slot, bool returnToDeck = false)
    {
        int index = Slots.IndexOf(slot);
        if (index == -1) 
            return;
        
        Card card = _slotCards[index];
        if (card == null) 
            return;
        
        _slotCards[index] = null;
        card.SetIsInSlotState(false);
        card.CurrentSlotIndex = -1;
        
        if (returnToDeck)
            GameController.I.Deck.ReturnCardToDeck(card);
    }
    
    public Dictionary<SampleType, bool[]> GetPlaybackPatterns()
    {
        var result = new Dictionary<SampleType, bool[]>();
        for (int i = 0; i < Slots.Count; i++)
        {
            if (!Slots[i].gameObject.activeSelf) 
                continue;
            
            Card card = _slotCards[i];
            if (card != null && card.PatternData != null)
            {
                SampleType slotType = Slots[i].SampleData.Type;
                bool[] steps = ParsePattern(card.PatternData.Rhythm);
                result[slotType] = steps;
            }
        }
        
        return result;
    }
    
    private bool[] ParsePattern(string pattern)
    {
        bool[] steps = new bool[16];
        
        for (int i = 0; i < 16 && i < pattern.Length; i++)
            steps[i] = pattern[i] == '1';
        
        return steps;
    }
    
    public void ClearAllSlots()
    {
        for (int i = 0; i < Slots.Count; i++)
        {
            if (_slotCards[i] != null)
            {
                GameController.I.Deck.ReturnCardToDeck(_slotCards[i]);
                _slotCards[i] = null;
            }
        }
        DisableAllSlotIndicators();
    }
    
    public Card GetCardInSlot(Slot slot)
    {
        int index = Slots.IndexOf(slot);
        return index >= 0 ? _slotCards[index] : null;
    }
    
    public void UpdateCardsRotation(int stepIndex)
    {
        foreach (var slot in Slots)
        {
            if (!slot.gameObject.activeSelf) continue;
            Card card = GetCardInSlot(slot);
            if (card != null)
                card.SetRotationAngle(stepIndex);
        }
    }

    public void ShowCardsRotationIndicator(bool show)
    {
        foreach (var slot in Slots)
        {
            if (!slot.gameObject.activeSelf) continue;
            Card card = GetCardInSlot(slot);
            if (card != null)
                card.ShowRotationIndicator(show);
        }
    }
}