using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Configs", menuName = "SO/Configs")]
public class Configs : ScriptableObject
{
    public List<TapeData> Tapes = new();
    public List<PatternData> Patterns = new();
    
    public List<PatternData> GetRandomPatternsForTape(TapeData tape)
    {
        var result = new List<PatternData>();
        foreach (var sample in tape.Samples)
        {
            var candidates = Patterns
                .Where(p => p.DifficultyLevel == tape.DifficultyLevel && p.SampleType == sample.Type)
                .ToList();
            if (candidates.Count > 0)
                result.Add(candidates[Random.Range(0, candidates.Count)]);
            else
            {
                Debug.LogWarning($"No pattern for {sample.Type} at diff {tape.DifficultyLevel}");
                result.Add(null);
            }
        }
        return result;
    }
    
    public List<PatternData> GetTutorialPatterns(TapeData tape)
    {
        var result = new List<PatternData>();
        var usedRhythms = new HashSet<string>();
        foreach (var sample in tape.Samples)
        {
            var candidates = Patterns
                .Where(p => p.DifficultyLevel == tape.DifficultyLevel && p.SampleType == sample.Type)
                .ToList();
            foreach (var pattern in candidates)
            {
                if (!usedRhythms.Contains(pattern.Rhythm))
                {
                    result.Add(pattern);
                    usedRhythms.Add(pattern.Rhythm);
                }
            }
        }
        Shuffle(result);
        return result;
    }
    
    public List<PatternData> AddExtraPatterns(List<PatternData> basePatterns, int extraMin, int extraMax)
    {
        var result = new List<PatternData>(basePatterns);
        var usedRhythms = new HashSet<string>(basePatterns.Select(p => p.Rhythm));
        
        int extraCount = Random.Range(extraMin, extraMax + 1);
        var available = Patterns.Where(p => !usedRhythms.Contains(p.Rhythm)).ToList();
        
        for (int i = 0; i < extraCount && available.Count > 0; i++)
        {
            int idx = Random.Range(0, available.Count);
            result.Add(available[idx]);
            usedRhythms.Add(available[idx].Rhythm);
            available.RemoveAt(idx);
        }
        
        Shuffle(result);
        return result;
    }
    
    private void Shuffle<T>(IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }
    
    public List<TapeData> GetTapesByDifficulty(int difficulty)
    {
        var filtered = Tapes.Where(t => t.DifficultyLevel == difficulty).ToList();
        Shuffle(filtered);
        return filtered;
    }
    
    public TapeData GetRandomTapeByDifficulty(int difficulty)
    {
        var filtered = Tapes.Where(t => t.DifficultyLevel == difficulty).ToList();
        return filtered.Count > 0 ? filtered[Random.Range(0, filtered.Count)] : null;
    }
    
    public List<SampleColorMapping> sampleColors = new List<SampleColorMapping>();
    public Color GetColorForSampleType(SampleType type)
    {
        foreach (var mapping in sampleColors)
            if (mapping.type == type)
                return mapping.color;
        return Color.white;
    }
}

[System.Serializable]
public class SampleColorMapping
{
    public SampleType type;
    public Color color;
}