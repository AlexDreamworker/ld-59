using UnityEngine;
using UnityEngine.UI;

public class Tape : MonoBehaviour
{
    public Image ImageBackground;
    private Button _button;
    private TapeData _tapeData;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnTapeClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnTapeClicked);
    }

    public void SetTapeData(TapeData tapeData)
    {
        _tapeData = tapeData;
    }

    public void UpdateColor(Color color)
    {
        ImageBackground.color = color;
    }

    public void OnTapeClicked()
    {
        if (_tapeData != null)
        {
            GameController.I.TapeStack.SelectTape(this);
            GameController.I.SelectTape(_tapeData);
        }
    }
    
    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }
}