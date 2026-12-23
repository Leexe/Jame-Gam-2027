using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
	[SerializeField]
	private string _startLevelSceneName;

	[SerializeField]
	private Button _startButton;

	[SerializeField]
	private TransitionUI _transitionUI;

	private void OnEnable()
	{
		_startButton.onClick.AddListener(StartGame);
		_transitionUI.FadeIn(0.5f);
	}

	private void OnDisable()
	{
		_startButton.onClick.RemoveListener(StartGame);
	}

	//

	private void StartGame()
	{
		if (_transitionUI.IsTransitioning)
		{
			return;
		}

		AudioManager.Instance.PlayOneShot(FMODEvents.Instance.StartGame_Sfx);
		_transitionUI.FadeOut(SwitchScenes);
	}

	private void SwitchScenes()
	{
		LevelManager.Instance.SwitchScenes(_startLevelSceneName);
	}
}
