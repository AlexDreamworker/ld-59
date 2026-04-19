using UnityEngine;
using UnityEngine.UI;

public class CardBeatPoint : MonoBehaviour
{
    public Image ImageBackground;

    public void SetColor(Color color)
    {
        ImageBackground.color = color;
    }
}
