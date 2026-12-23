using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private HealthController _healthController;

	[SerializeField]
	private Image _bar;

	[SerializeField]
	private Image _delayBar;
}
