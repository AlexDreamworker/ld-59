using UnityEngine;

public class Storage : MonoBehaviour
{
    public static Storage I { get; private set; }

    public bool[] _heroFingers;
    public bool[] _enemyFingers;

    [Space] 
    public bool IsRoundWin;
    public bool IsGameWin;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public void CutHeroFinger(int index)
    {
        if (index >= 0 && index < 10)
            _heroFingers[index] = false;
        else
            Debug.LogWarning($"CutHeroFinger: index {index} out of range");
    }

    public void CutEnemyFinger(int index)
    {
        if (index >= 0 && index < 10)
            _enemyFingers[index] = false;
        else
            Debug.LogWarning($"CutEnemyFinger: index {index} out of range");
    }

    public bool IsHeroFingerAlive(int index)
    {
        return index >= 0 && index < 10 && _heroFingers[index];
    }

    public bool IsEnemyFingerAlive(int index)
    {
        return index >= 0 && index < 10 && _enemyFingers[index];
    }

    public int GetHeroAliveCount()
    {
        int count = 0;
        for (int i = 0; i < 10; i++)
            if (_heroFingers[i]) count++;
        return count;
    }

    public int GetEnemyAliveCount()
    {
        int count = 0;
        for (int i = 0; i < 10; i++)
            if (_enemyFingers[i]) count++;
        return count;
    }
    
    // Отрезать случайный живой палец героя, вернуть индекс отрезанного (или -1, если нет)
    public int CutRandomHeroFinger()
    {
        int index = GetRandomAliveHeroFinger();
        if (index != -1)
            CutHeroFinger(index);
        return index;
    }

    public int CutRandomEnemyFinger()
    {
        int index = GetRandomAliveEnemyFinger();
        if (index != -1)
            CutEnemyFinger(index);
        return index;
    }

    private int GetRandomAliveHeroFinger()
    {
        var aliveIndices = new System.Collections.Generic.List<int>();
        for (int i = 0; i < 10; i++)
            if (_heroFingers[i]) aliveIndices.Add(i);
        if (aliveIndices.Count == 0) return -1;
        return aliveIndices[Random.Range(0, aliveIndices.Count)];
    }

    private int GetRandomAliveEnemyFinger()
    {
        var aliveIndices = new System.Collections.Generic.List<int>();
        for (int i = 0; i < 10; i++)
            if (_enemyFingers[i]) aliveIndices.Add(i);
        if (aliveIndices.Count == 0) return -1;
        return aliveIndices[Random.Range(0, aliveIndices.Count)];
    }

    public void SetRoundWinState(bool isWin)
    {
        IsRoundWin = isWin;
    }

    public void SetGameWinState(bool isWin)
    {
        IsGameWin = isWin;
    }

    public void Reset()
    {
        _heroFingers = new bool[10];
        _enemyFingers = new bool[10];
        for (int i = 0; i < 10; i++)
        {
            _heroFingers[i] = true;
            _enemyFingers[i] = true;
        }
    }
}