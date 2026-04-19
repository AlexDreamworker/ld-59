using System;
using UnityEngine;

public class FinalController : MonoBehaviour
{
    public SceneLoader SceneLoader;

    public GameObject WinScreen;
    public GameObject LoseScreen;

    private void Start()
    {
        WinScreen.SetActive(Storage.I.IsGameWin);
        LoseScreen.SetActive(!Storage.I.IsGameWin);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneLoader.LoadScene(0);
            Storage.I.Reset();
        }
    }
}
