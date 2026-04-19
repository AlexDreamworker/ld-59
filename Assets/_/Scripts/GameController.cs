using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public Configs Configs;
    public TapePlayer TapePlayer;
    public TapeStack TapeStack;
    public Deck Deck;
    public Board Board;
    public BoardPlayer BoardPlayer;
    public RectTransform BoardCardsStorage;
    public GameObject CheckResult;
    public FingersDisplay FingersDisplay;
    public SceneLoader SceneLoader;
    public ResultDisplay ResultDisplay;
    public GameObject Block;

    [Space] 
    public Image ImageCurtain;
    public float Duration;

    [Space] 
    public Image ImageTapeInTapePlayer;
    public GameObject TapeInTapePlayer;

    [Space] 
    public GameObject TextTakeTape;
    public GameObject TextListen;
    public GameObject TextChoose;
    
    
    public static GameController I { get; private set; }
    public bool IsTapeLoaded;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }
    
    private void Start()
    {
        SetViewsVisibility(false, false, false, false);
        // Debug.Log($"<color=orange>*** ROUND {Storage.I.GetEnemyAliveCount()} ***</color>");
        var allTapes = Configs.GetTapesByDifficulty(Storage.I.GetEnemyAliveCount());
        TapeStack.LoadTapesData(allTapes);
        
        Block.SetActive(false);
        TapeInTapePlayer.SetActive(false);
        
        TextTakeTape.SetActive(allTapes.Count < 2);
        TextChoose.SetActive(allTapes.Count > 1);
        
        TextListen.SetActive(false);
        
        CheckResult.SetActive(false);

        ImageCurtain.color = new Color(0f, 0f, 0f, 1f);
        ImageCurtain.DOFade(0f, Duration).SetEase(Ease.InElastic);
    }
    
    public void SelectTape(TapeData tape)
    {
        List<PatternData> correctPatterns = Configs.GetRandomPatternsForTape(tape);
        List<PatternData> deckPatterns;

        switch (tape.DifficultyLevel)
        {
            case 10:
            case 9:
                deckPatterns = Configs.GetTutorialPatterns(tape);
                break;
            case 8:
            case 7:
            case 6:
                deckPatterns = Configs.AddExtraPatterns(correctPatterns, 1, 1);
                break;
            case 5:
            case 4:
                deckPatterns = Configs.AddExtraPatterns(correctPatterns, 1, 2);
                break;
            case 3:
            case 2:
                deckPatterns = Configs.AddExtraPatterns(correctPatterns, 2, 2);
                break;
            default:
                deckPatterns = Configs.AddExtraPatterns(correctPatterns, 3, 3);
                break;
        }
        
        Board.ClearAllSlots();
        Deck.ResetDeck();
        SetViewsVisibility(false, false, false, false);
        
        if (TapePlayer.IsPlaying) TapePlayer.Stop();
        
        TapePlayer.LoadData(tape, correctPatterns);
        BoardPlayer.LoadData(tape);
        Deck.UpdateAllCards(deckPatterns);
        Board.LoadData(tape);
        
        IsTapeLoaded = true;
        ImageTapeInTapePlayer.color = tape.Color;
        TapeInTapePlayer.SetActive(true);
        
        TapeStack.View.SetActive(false);
        
        TextTakeTape.SetActive(false);
        TextChoose.SetActive(false);
        TextListen.SetActive(true);
    }
    
    public void SetViewsVisibility(bool board, bool deck, bool boardPlayer, bool checkResult)
    {
        Board.View.SetActive(board);
        Deck.View.SetActive(deck);
        BoardPlayer.View.SetActive(boardPlayer);
        CheckResult.SetActive(checkResult);
    }
    
    public void TapePlayerWorkCompleted()
    {
        SetViewsVisibility(true, true, true, true);
    }
    
    public void CheckResults()
    {
        Block.SetActive(true);
        
        Dictionary<SampleType, bool[]> tapePatterns = TapePlayer.GetPatterns();
        Dictionary<SampleType, bool[]> boardPatterns = Board.GetPlaybackPatterns();
        
        if (ArePatternsEqual(tapePatterns, boardPatterns))
        {
            Storage.I.SetRoundWinState(true);
        }
        else
        {
            Storage.I.SetRoundWinState(false);
        }
        
        LogComparisonResult();
    }
    
    private bool ArePatternsEqual(Dictionary<SampleType, bool[]> expected, Dictionary<SampleType, bool[]> actual)
    {
        if (expected.Count != actual.Count) return false;
        foreach (var kvp in expected)
        {
            SampleType type = kvp.Key;
            bool[] expectedSteps = kvp.Value;
            if (!actual.ContainsKey(type)) return false;
            bool[] actualSteps = actual[type];
            if (expectedSteps.Length != actualSteps.Length) return false;
            for (int i = 0; i < expectedSteps.Length; i++)
                if (expectedSteps[i] != actualSteps[i]) return false;
        }
        return true;
    }
    
    public void LogComparisonResult()
    {
        var tapePatterns = TapePlayer.GetPatterns();
        var boardPatterns = Board.GetPlaybackPatterns();
    
        var tapeSamples = TapePlayer.CurrentTape.Samples;
        List<bool> results = new List<bool>();
    
        foreach (var sample in tapeSamples)
        {
            SampleType type = sample.Type;
            bool matched = false;
        
            if (tapePatterns.ContainsKey(type) && boardPatterns.ContainsKey(type))
            {
                bool[] expected = tapePatterns[type];
                bool[] actual = boardPatterns[type];
                if (expected.Length == actual.Length)
                {
                    bool allEqual = true;
                    for (int i = 0; i < expected.Length; i++)
                        if (expected[i] != actual[i]) { allEqual = false; break; }
                    matched = allEqual;
                }
            }
            results.Add(matched);
        }
    
        string output = "[ " + string.Join(", ", results) + " ]";
        Debug.Log($"Comparison result: {output}");
        
        if (ResultDisplay != null)
            ResultDisplay.Show(results.ToArray());
    }

    public void SwitchSceneToHands()
    {
        ImageCurtain.DOFade(1f, Duration).SetEase(Ease.InOutElastic).onComplete += () =>
        {
            SceneLoader.LoadScene(2);
        };
    }

    public void EnableCheckResult()
    {
        CheckResult.SetActive(true);
    }
    
    private void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Q)) SceneLoader.LoadScene(2);
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneLoader.LoadScene(0);
            Storage.I.Reset();
        }
    }
}