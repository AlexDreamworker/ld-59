using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandsController : MonoBehaviour
{
    public SceneLoader SceneLoader;
    public GameObject Block;
    public Image ImageCurtain;
    public float Duration;
    public GameObject TextHero;
    public GameObject TextEnemy;
    
    [Space]
    public GameObject HeroHands;
    public GameObject EnemyHands;
    
    [Space]
    public Image[] HeroFingers;

    [Space]
    public Image[] EnemyFingers;

    [Space] 
    public float DelayTime;

    private void Start()
    {
        HeroHands.SetActive(!Storage.I.IsRoundWin);
        EnemyHands.SetActive(Storage.I.IsRoundWin);

        UpdateDisplay();
        SubscribeFingers();
        
        Block.SetActive(false);
        
        ImageCurtain.color = new Color(0f, 0f, 0f, 1f);
        ImageCurtain.DOFade(0f, Duration).SetEase(Ease.InBack);
    }
    
    public void UpdateDisplay()
    {
        if (Storage.I == null)
        {
            Debug.LogWarning("Storage not found!");
            return;
        }

        for (int i = 0; i < HeroFingers.Length && i < 10; i++)
        {
            bool isAlive = Storage.I.IsHeroFingerAlive(i);
            HeroFingers[i].gameObject.SetActive(isAlive);
        }

        for (int i = 0; i < EnemyFingers.Length && i < 10; i++)
        {
            bool isAlive = Storage.I.IsEnemyFingerAlive(i);
            EnemyFingers[i].gameObject.SetActive(isAlive);
        }
    }
    
    private void SubscribeFingers()
    {
        for (int i = 0; i < HeroFingers.Length; i++)
        {
            if (HeroFingers[i] != null)
            {
                Button btn = HeroFingers[i].GetComponent<Button>();
                if (btn != null)
                {
                    int index = i;
                    btn.onClick.AddListener(() => OnHeroFingerClick(index));
                }
            }
        }

        for (int i = 0; i < EnemyFingers.Length; i++)
        {
            if (EnemyFingers[i] != null)
            {
                Button btn = EnemyFingers[i].GetComponent<Button>();
                if (btn != null)
                {
                    int index = i;
                    btn.onClick.AddListener(() => OnEnemyFingerClick(index));
                }
            }
        }
    }

    private void OnHeroFingerClick(int index)
    {
        Block.SetActive(true);
        TextHero.SetActive(false);
        
        if (Storage.I.IsHeroFingerAlive(index))
        {
            Storage.I.CutHeroFinger(index);
            UpdateDisplay();
            
            bool isDead = IsHeroDead();
            if (isDead)
            {
                Storage.I.SetGameWinState(false);
            }
            StartCoroutine(Delay(!isDead));
        }
    }

    private void OnEnemyFingerClick(int index)
    {
        Block.SetActive(true);
        TextEnemy.SetActive(false);
        
        if (Storage.I.IsEnemyFingerAlive(index))
        {
            Storage.I.CutEnemyFinger(index);
            UpdateDisplay();

            bool isDead = IsEnemyDead();
            if (isDead)
            {
                Storage.I.SetGameWinState(true);
            }
            StartCoroutine(Delay(!isDead));
        }
    }

    private IEnumerator Delay(bool isGameScene)
    {
        yield return new WaitForSeconds(DelayTime);

        if (isGameScene)
        {
            SwitchSceneToGame();
        }
        else
        {
            SwitchSceneToFinal();
        }
    }

    private void SwitchSceneToGame()
    {
        ImageCurtain.DOFade(1f, Duration).SetEase(Ease.InCirc).onComplete += () =>
        {
            SceneLoader.LoadScene(1);
        };
    }

    private void SwitchSceneToFinal()
    {
        ImageCurtain.DOFade(1f, Duration).SetEase(Ease.InCirc).onComplete += () =>
        {
            SceneLoader.LoadScene(1);
        };
    }
    
    private bool IsHeroDead()
    {
        foreach (var finger in HeroFingers)
            if (finger != null && finger.gameObject.activeSelf)
                return false;
        return true;
    }

    private bool IsEnemyDead()
    {
        foreach (var finger in EnemyFingers)
            if (finger != null && finger.gameObject.activeSelf)
                return false;
        return true;
    }
}
