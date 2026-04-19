using UnityEngine;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    public Image ImageBackground;
    public Image Indicator;

    public SampleData SampleData;
    
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(SlotClicked);   
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(SlotClicked);
    }

    public void SlotClicked()
    {
        GameController.I.Board.OnSlotClicked(this);
    }

    public void SetImageColor(Color color)
    {
        ImageBackground.color = color;
    }

    public void SetSample(SampleData sampleData)
    {
        SampleData = sampleData;
    }

    public void SetIndicatorState(bool isEnabled)
    {
        Indicator.gameObject.SetActive(isEnabled);
    }
}
