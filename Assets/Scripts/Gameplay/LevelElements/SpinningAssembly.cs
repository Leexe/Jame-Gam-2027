using UnityEngine;

// a spinning thing.
// the children do not spin with it.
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
			_initialOffsets[i] = _elements[i].position - _visual.position;
		}
	}

	protected override void OnFixedUpdate(float fixedDt)
	{
		_angle += _spinRate * fixedDt;

		_visual.rotation = _angle + _initialVisualRotation;
		var quat = Quaternion.Euler(0f, 0f, _angle);

		for (int i = 0; i < _elements.Length; i++)
		{
			_elements[i].MovePosition(_visual.position + (Vector2)(quat * _initialOffsets[i]));
		}
	}

	private void OnDrawGizmos()
	{
        float largestDistance = 1f;

		foreach (Rigidbody2D rb in _elements)
		{
			Gizmos.color = Color.limeGreen;
			Gizmos.DrawLine(transform.position, rb.transform.position);
            largestDistance = Mathf.Max(largestDistance, Vector2.Distance(transform.position, rb.transform.position));
		}

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, largestDistance);
	}
}
