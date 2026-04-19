using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class StartController : MonoBehaviour
{
    public SceneLoader SceneLoader;
    public Image ImageCurtain;
    public float Duration = 1f;

    public void SwitchScene()
    {
        ImageCurtain.DOFade(1f, Duration).onComplete += () =>
        {
            SceneLoader.LoadScene(1);
        };
    }
}
