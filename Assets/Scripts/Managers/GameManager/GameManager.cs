using System;
using PrimeTween;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    private void Start()
    {
        LevelManager.Instance.HideCursor();
    }
}
