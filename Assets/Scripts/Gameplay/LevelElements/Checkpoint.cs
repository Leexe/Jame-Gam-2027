using UnityEngine;

[SelectionBase]
[RequireComponent(typeof(BoxCollider2D))]
public class Checkpoint : MonoBehaviour
{
	[SerializeField]
	private Transform _spawnPoint;

	[SerializeField]
	private SpriteRenderer _marker;

	[SerializeField]
	private BoxCollider2D _collider;

	[SerializeField]
	private LayerMask _playerLayerMask;

	[SerializeField]
	private Color _activeColor = Color.green;

	[SerializeField]
	private Color _inactiveColor = Color.red;

	private bool _hasBeenActivated;

	public Vector2 SpawnPosition => _spawnPoint ? _spawnPoint.position : transform.position;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if ((_playerLayerMask.value & (1 << other.gameObject.layer)) != 0)
		{
			GameManager.Instance.ActivateCheckpoint(this);
		}
	}

	public void SetActiveMarker(bool active)
	{
		if (_marker)
		{
			_marker.color = active ? _activeColor : _inactiveColor;
		}

		if (active && !_hasBeenActivated)
		{
			_hasBeenActivated = true;
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Respawn_Sfx);
		}
	}
}
