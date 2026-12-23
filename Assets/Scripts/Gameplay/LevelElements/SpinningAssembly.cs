using UnityEngine;

// The visual rotates, while the elements orbit without inheriting its rotation.
[SelectionBase]
public class SpinningAssembly : TimeScaleBehaviour
{
	[Header("Params")]
	[SerializeField]
	private Rigidbody2D _visual;

	[SerializeField]
	private Rigidbody2D[] _elements;

	[SerializeField]
	private float _spinRate;

	[SerializeField]
	[Tooltip("Optional line from the pivot to each orbiting element.")]
	private LineRenderer _pivotLinePrefab;

	private float _angle;
	private float _initialVisualRotation;
	private Vector2[] _initialOffsets;

	private void Start()
	{
		_angle = 0f;
		_initialOffsets = new Vector2[_elements.Length];
		_initialVisualRotation = _visual.rotation;
		for (int i = 0; i < _elements.Length; i++)
		{
			Rigidbody2D element = _elements[i];
			if (!element)
			{
				continue;
			}

			_initialOffsets[i] = element.position - _visual.position;
			if (_pivotLinePrefab)
			{
				// The pivot carries the line through the same rotation as the element.
				LineRenderer line = Instantiate(_pivotLinePrefab, _visual.transform, false);
				line.SetPosition(1, line.transform.InverseTransformPoint(element.transform.position));
			}
		}
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		_angle += _spinRate * fixedDt;

		_visual.MoveRotation(_angle + _initialVisualRotation);
		var quat = Quaternion.Euler(0f, 0f, _angle);

		for (int i = 0; i < _elements.Length; i++)
		{
			if (_elements[i])
			{
				_elements[i].MovePosition(_visual.position + (Vector2)(quat * _initialOffsets[i]));
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (!_visual || _elements == null || _elements.Length == 0)
		{
			return;
		}

		Vector3 pivot = _visual.transform.position;
		float largestDistance = 0f;
		Gizmos.color = Color.limeGreen;
		foreach (Rigidbody2D element in _elements)
		{
			if (!element)
			{
				continue;
			}

			Vector3 position = element.transform.position;
			Gizmos.DrawLine(pivot, position);
			largestDistance = Mathf.Max(largestDistance, Vector2.Distance(pivot, position));
		}

		Gizmos.color = Color.white;
		Gizmos.DrawWireSphere(pivot, largestDistance);
	}
}
