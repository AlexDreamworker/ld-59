using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TapePlayer : MonoBehaviour
{
    public GameObject View;
    
    [Space]
    public AudioSource AudioSource;
    public Image ImageIndicator;
    
    [Space]
    public TapeData CurrentTape;
    public List<PatternData> CurrentPatterns = new();
    
    [Space]
    public bool IsPlaying;
    public bool IsFirstPlayCompleted;
    
    private Dictionary<SampleType, bool[]> _patterns = new();
    private Coroutine _rhythmCoroutine;

    public void LoadData(TapeData tapeData, List<PatternData> patterns)
    {
        IsFirstPlayCompleted = false;
        
        CurrentTape = tapeData;
        CurrentPatterns = patterns;
        ParseAllPatterns(patterns);
    }
    
    private void ParseAllPatterns(List<PatternData> patterns)
    {
        _patterns.Clear();
        foreach (var pattern in patterns)
        {
            bool[] steps = ParsePattern(pattern.Rhythm);
            _patterns[pattern.SampleType] = steps;
        }
    }
    
    private bool[] ParsePattern(string pattern)
    {
        bool[] steps = new bool[16];
        for (int i = 0; i < 16 && i < pattern.Length; i++)
            steps[i] = pattern[i] == '1';
        return steps;
    }
    
    public void SwitchTapeWork()
    {
        if (GameController.I.IsTapeLoaded == false)
            return;
        
        if (IsPlaying) 
            Stop();
        else 
            Play();
    }
    
    public Dictionary<SampleType, bool[]> GetPatterns()
    {
        return new Dictionary<SampleType, bool[]>(_patterns);
    }
    
    private void Play()
    {
        if (_rhythmCoroutine != null) 
            StopCoroutine(_rhythmCoroutine);
        
        GameController.I.BoardPlayer.Stop();
        
        IsPlaying = true;
        SwitchIndicatorColor();
        _rhythmCoroutine = StartCoroutine(PlayRhythmPrecise());
    }
    
    public void Stop()
    {
        if (IsFirstPlayCompleted == false)
            return;
        
        if (_rhythmCoroutine != null) 
            StopCoroutine(_rhythmCoroutine);
        
        IsPlaying = false;
        SwitchIndicatorColor();
        _rhythmCoroutine = null;
        
        GameController.I.TapePlayerWorkCompleted();
    }
    
    private IEnumerator PlayRhythmPrecise()
    {
        double stepDuration = 60.0 / (CurrentTape.Bpm * 4);
        double startTime = AudioSettings.dspTime;
        
        for (int step = 0; step < 16; step++)
        {
            double schedule = startTime + step * stepDuration;
            while (AudioSettings.dspTime < schedule)
                yield return null;
            
            foreach (var kvp in _patterns)
            {
                if (kvp.Value[step])
                {
                    AudioClip clip = GetClipByType(kvp.Key);
                    
                    if (clip != null)
                        AudioSource.PlayOneShot(clip);
                }
            }
        }
        
        IsFirstPlayCompleted = true;
        Stop();
    }
    
    private AudioClip GetClipByType(SampleType type)
    {
        return CurrentTape.GetSampleByType(type);
    }

    public void SwitchIndicatorColor()
    {
        ImageIndicator.color = IsPlaying ? Color.green : Color.black;
    }
}