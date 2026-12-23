using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ProximityUI : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private LayerMask _triggerLayers;

	[SerializeField, Min(0f)]
	private float _fadeInDuration;

	[SerializeField, Min(0f)]
	private float _fadeOutDuration = 0.25f;

	private readonly HashSet<Collider2D> _inside = new();
	private Tween _fadeTween;
	private bool _interactable;
	private bool _blocksRaycasts;

	private void Awake()
	{
		if (_triggerLayers.value == 0)
		{
			_triggerLayers = LayerMask.GetMask("Player");
		}

		_interactable = _canvasGroup.interactable;
		_blocksRaycasts = _canvasGroup.blocksRaycasts;
		SetVisible(false, 0f);
	}

	private void OnDisable()
	{
		_inside.Clear();
		if (_canvasGroup)
		{
			SetVisible(false, 0f);
		}
	}

	private void OnTriggerEnter2D(Collider2D other) => TrackCollider(other);

	// Also detect players already inside when this component is re-enabled.
	private void OnTriggerStay2D(Collider2D other) => TrackCollider(other);

	private void TrackCollider(Collider2D other)
	{
		if (!isActiveAndEnabled || (_triggerLayers.value & (1 << other.gameObject.layer)) == 0)
		{
			return;
		}

		if (_inside.Add(other) && _inside.Count == 1)
		{
			SetVisible(true, _fadeInDuration);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (_inside.Remove(other) && _inside.Count == 0)
		{
			SetVisible(false, _fadeOutDuration);
		}
	}

	private void SetVisible(bool visible, float duration)
	{
		_fadeTween.Stop();
		_canvasGroup.interactable = visible && _interactable;
		_canvasGroup.blocksRaycasts = visible && _blocksRaycasts;

		float alpha = visible ? 1f : 0f;
		if (duration <= 0f || Mathf.Approximately(_canvasGroup.alpha, alpha))
		{
			_canvasGroup.alpha = alpha;
			return;
		}

		_fadeTween = Tween.Alpha(_canvasGroup, alpha, duration);
	}
}
