using UnityEngine;

// a spinning thing. 
// the children do not spin with it.
public class SpinningAssembly : TimeScaleBehaviour
{
    [Header("Params")]
    public Rigidbody2D Rb;

    public Rigidbody2D Visual;
    public Rigidbody2D[] Elements;

    public float SpinRate;

    private float _angle;
    private float _initialVisualRotation;
    private Vector2[] _initialOffsets;

    private void Start()
    {
        _angle = 0f;
        _initialOffsets = new Vector2[Elements.Length];
        _initialVisualRotation = Visual.rotation;
        for (int i = 0; i < Elements.Length; i++)
        {
            _initialOffsets[i] = Elements[i].position - Visual.position;
        }
    }

	protected override void OnFixedUpdate(float fixedDt)
	{
        _angle += SpinRate * fixedDt;
        
        Visual.rotation = _angle + _initialVisualRotation;
        var quat = Quaternion.Euler(0f, 0f, _angle);

        for (int i = 0; i < Elements.Length; i++)
        {
            Elements[i].MovePosition(Rb.position + (Vector2)(quat * _initialOffsets[i]));
        }
	}

    private void OnDrawGizmos()
    {
        foreach (Rigidbody2D rb in Elements)
        {
            Gizmos.color = Color.limeGreen;
            Gizmos.DrawLine(transform.position, rb.transform.position);
        }
    }
}
