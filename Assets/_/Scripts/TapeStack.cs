using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TapeStack : MonoBehaviour
{
    public GameObject View;
    
    [Space]
    public HorizontalLayoutGroup HorizontalLayout;
    
    public List<Tape> Tapes;

    private List<TapeData> _tapeDatas = new();
    
    private Tape _currentSelectedTape;

    public void LoadTapesData(List<TapeData> tapeDatas)
    {
        _tapeDatas = tapeDatas;
        
        UpdateTapesView();
        
        if (_currentSelectedTape != null)
            _currentSelectedTape.SetVisible(true);
        
        _currentSelectedTape = null;
    }
    
    private void UpdateTapesView()
    {
        for (int i = 0; i < Tapes.Count; i++)
        {
            if (i < _tapeDatas.Count)
            {
                Tapes[i].gameObject.SetActive(true);
                Tapes[i].SetTapeData(_tapeDatas[i]);
                Tapes[i].UpdateColor(_tapeDatas[i].Color);
            }
            else
            {
                Tapes[i].gameObject.SetActive(false);
            }
        }

        StartCoroutine(HorizontalLayoutDelay());
    }
    
    public void SelectTape(Tape tape)
    {
        if (_currentSelectedTape == tape) return;
        
        if (_currentSelectedTape != null)
            _currentSelectedTape.SetVisible(true);
        
        _currentSelectedTape = tape;
        _currentSelectedTape.SetVisible(false);
    }

    private IEnumerator HorizontalLayoutDelay()
    {
        HorizontalLayout.enabled = true;
        yield return new WaitForSeconds(0.5f);
        HorizontalLayout.enabled = false;
    }
}
