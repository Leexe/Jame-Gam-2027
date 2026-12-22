using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
	[SerializeField]
	private string _startLevelSceneName;

	[SerializeField]
	private Button _startButton;

	private void OnEnable()
	{
		_startButton.onClick.AddListener(StartGame);
	}

	private void OnDisable()
	{
		_startButton.onClick.RemoveListener(StartGame);
	}

	//

	private void StartGame()
	{
		LevelManager.Instance.SwitchScenes(_startLevelSceneName);
	}
}
