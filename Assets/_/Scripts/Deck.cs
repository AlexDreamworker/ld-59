using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Deck : MonoBehaviour
{
    public GameObject View;
    
    [Space]
    public HorizontalLayoutGroup HorizontalLayout;
    public RectTransform DeckRectTransform;
    
    public List<Card> Cards;
    
    private void Start()
    {
        DeckRectTransform = HorizontalLayout.gameObject.GetComponent<RectTransform>();
    }
    
    public void ResetDeck()
    {
        foreach (var card in Cards)
        {
            if (card.IsInSlot)
            {
                Slot slot = GetSlotByCard(card);
                if (slot != null)
                    GameController.I.Board.RemoveCard(slot, true);
            }
            else
            {
                card.transform.SetParent(DeckRectTransform, false);
            }
            card.gameObject.SetActive(false);
        }
    }

    public void UpdateAllCards(List<PatternData> patterns)
    {
        for (int i = 0; i < patterns.Count; i++)
        {
            Cards[i].SetPatternData(patterns[i]);
            Cards[i].gameObject.SetActive(true);
        }
        
        DisableExtraCards(patterns.Count);
    }
    
    private void DisableExtraCards(int activeCount)
    {
        for (int i = activeCount; i < Cards.Count; i++)
        {
            if (Cards[i] != null)
            {
                Cards[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnCardClicked(Card card)
    {
        GameController.I.BoardPlayer.Stop();
        
        if (!card.IsInSlot)
        {
            Slot targetSlot = GameController.I.Board.CurrentSlot;
            if (targetSlot == null) return;
        
            MovePosition(card.GetComponent<RectTransform>(), 
                targetSlot.GetComponent<RectTransform>(), 
                GameController.I.BoardCardsStorage);
        
            GameController.I.Board.PlaceCard(card, targetSlot);
            
            GameController.I.Board.DisableAllSlotIndicators();
            
            card.Colorize(GameController.I.Configs.GetColorForSampleType(targetSlot.SampleData.Type));

            GameController.I.EnableCheckResult();
        }
        else
        {
            Slot slot = GetSlotByCard(card);
            if (slot != null)
                GameController.I.Board.RemoveCard(slot, true);
            
            card.Colorize(Color.white);
        }
    }
    
    private Slot GetSlotByCard(Card card)
    {
        foreach (var slot in GameController.I.Board.Slots)
        {
            if (GameController.I.Board.GetCardInSlot(slot) == card)
                return slot;
        }
        return null;
    }
    
    private void MovePosition(RectTransform target, RectTransform position, RectTransform parent)
    {
        Vector3 worldSlotCenter = position.TransformPoint(position.rect.center);
        target.SetParent(parent, false);
        Vector3 localPos = parent.InverseTransformPoint(worldSlotCenter);
        target.anchorMin = target.anchorMax = target.pivot = new Vector2(0.5f, 0.5f);
        target.anchoredPosition = localPos;
    }
    
    public void ReturnCardToDeck(Card card)
    {
        if (card == null) return;
    
        MovePosition(card.GetComponent<RectTransform>(), 
            DeckRectTransform, 
            DeckRectTransform);
        card.SetIsInSlotState(false);
        card.CurrentSlotIndex = -1;
    }
}
