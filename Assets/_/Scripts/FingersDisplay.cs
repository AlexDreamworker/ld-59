using UnityEngine;
using UnityEngine.UI;

public class FingersDisplay : MonoBehaviour
{
    [Space]
    public Image[] HeroFingers;

    [Space]
    public Image[] EnemyFingers;

    private void Start()
    {
        UpdateDisplay();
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
}