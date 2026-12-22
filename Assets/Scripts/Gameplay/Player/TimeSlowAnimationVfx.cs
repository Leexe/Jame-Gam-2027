using Animancer;
using Sirenix.OdinInspector;
using UnityEngine;

public class TimeSlowAnimationVfx : MonoBehaviour
{
	[Title("Header")]
	[SerializeField]
	private PlayerTimeStopController _playerTimeStopController;

	[SerializeField]
	private Transform _clockPosition;

	[SerializeField]
	private AnimancerComponent _animancer;

	[SerializeField]
	private AnimationClip _timeSlowAnimation;

	private void OnEnable()
	{
		_playerTimeStopController.OnTimeStopStart += PlayAnimation;
	}

	private void PlayAnimation()
	{
		transform.position = _clockPosition.position;
		_animancer.Play(_timeSlowAnimation).Time = 0f;
	}
}
