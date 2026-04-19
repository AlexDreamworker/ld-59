using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TapeData
{
    public int Bpm;
    public int DifficultyLevel;
    public Color Color = Color.white;
    public List<SampleData> Samples;

    public AudioClip GetSampleByType(SampleType type)
    {
        SampleData sample = Samples.Find(x => x.Type == type);
        return sample?.Clip;
    }
}