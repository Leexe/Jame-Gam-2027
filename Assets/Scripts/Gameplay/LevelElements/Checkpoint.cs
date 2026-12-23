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
	private ParticleSystem _particleSystem;

	[SerializeField]
	private Sprite _activeSprite;

	[SerializeField]
	private Sprite _inactiveSprite;

	private bool _hasBeenActivated;

	public Vector2 SpawnPosition => _spawnPoint ? _spawnPoint.position : transform.position;

	private void Start()
	{
		_particleSystem.Stop();
	}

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
			_marker.sprite = active ? _activeSprite : _inactiveSprite;
		}

		if (active && !_hasBeenActivated)
		{
			_hasBeenActivated = true;
			AudioManager.Instance.PlayOneShot(FMODEvents.Instance.Pause_Sfx);
			_particleSystem.Play();
		}
	}
}
