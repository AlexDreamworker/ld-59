using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BoardPlayer : MonoBehaviour
{
    public GameObject View;
    
    [Space]
    public AudioSource AudioSource;
    public Image ImageIndicator;
    public TapeData CurrentTape;
    public Board Board;

    public bool IsPlaying;
    private Coroutine _rhythmCoroutine;
    
    public void SwitchPlay()
    {
        if (GameController.I.IsTapeLoaded == false)
            return;
        
        if (IsPlaying) 
            Stop();
        else 
            Play();
    }
    
    public void LoadData(TapeData tapeData)
    {
        CurrentTape = tapeData;
    }

    public void Play()
    {
        if (_rhythmCoroutine != null) 
            StopCoroutine(_rhythmCoroutine);
    
        GameController.I.TapePlayer.Stop();
    
        // Показать индикаторы на картах в слотах
        GameController.I.Board.ShowCardsRotationIndicator(true);
    
        IsPlaying = true;
        SwitchIndicatorColor();
        _rhythmCoroutine = StartCoroutine(PlayRhythmFromBoard());
    }

    public void Stop()
    {
        if (_rhythmCoroutine != null) 
            StopCoroutine(_rhythmCoroutine);
    
        // Скрыть индикаторы
        GameController.I.Board.ShowCardsRotationIndicator(false);
    
        IsPlaying = false;
        SwitchIndicatorColor();
        _rhythmCoroutine = null;
        
        GameController.I.TextListen.SetActive(false);
    }

    private IEnumerator PlayRhythmFromBoard()
    {
        var patterns = GameController.I.Board.GetPlaybackPatterns();
        if (patterns.Count == 0)
        {
            Stop();
            yield break;
        }

        double stepDuration = 60.0 / (CurrentTape.Bpm * 4);
        double startTime = AudioSettings.dspTime;

        for (int step = 0; step < 16; step++)
        {
            double schedule = startTime + step * stepDuration;
            while (AudioSettings.dspTime < schedule)
                yield return null;

            // Обновляем угол поворота индикаторов на картах (перед звуком или после)
            GameController.I.Board.UpdateCardsRotation(step);

            foreach (var kvp in patterns)
            {
                if (kvp.Value[step])
                {
                    AudioClip clip = CurrentTape.GetSampleByType(kvp.Key);
                    if (clip != null)
                        AudioSource.PlayOneShot(clip);
                }
            }
        }

        Stop();
    }
    
    public void SwitchIndicatorColor()
    {
        ImageIndicator.color = IsPlaying ? Color.green : Color.black;
    }
}