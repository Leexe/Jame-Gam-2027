using Animancer;
using Player;
using UnityEngine;

public class PlayerVisualsController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Transform _root;

	[SerializeField]
	private CharacterController _characterController;

	[SerializeField]
	private AnimancerComponent _animancerComponent;

	private void Update()
	{
		SwapDirections();
	}

	private void SwapDirections()
	{
		if (_characterController.MovementState == MovementStates.Shoot)
		{
			return;
		}

		Vector3 localScale = _root.localScale;
		_root.localScale = new Vector3(
			(_characterController.LookDir == 1 ? 1 : -1) * Mathf.Abs(localScale.x),
			localScale.y,
			localScale.z
		);
	}
}
