using System.Collections;
using Animancer;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class BossEncounter : MonoBehaviour
{
	[SerializeField]
	private BossEnemy _boss;

	[SerializeField]
	private GameObject _winScreen;

	[SerializeField, Min(0f)]
	private float _winDelay = 2f;

	private void Awake()
	{
		_winScreen.SetActive(false);
	}

	private void OnEnable()
	{
		GameManager.Instance.OnLevelReset += ResetEncounter;
		_boss.Health.OnDeath += OnBossDeath;
	}

	private void OnDisable()
	{
		if (GameManager.Instance)
		{
			GameManager.Instance.OnLevelReset -= ResetEncounter;
		}
		_boss.Health.OnDeath -= OnBossDeath;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		GameManager game = GameManager.Instance;
		if (_boss.gameObject.activeSelf || !game.IsPlayerActive || other.attachedRigidbody != game.Player.Rb)
		{
			return;
		}

		_boss.Spawn();
	}

	private void ResetEncounter()
	{
		StopAllCoroutines();
		_winScreen.SetActive(false);
		_boss.ResetFight();
	}

	private void OnBossDeath()
	{
		AnimancerState death = _boss.PlayDeath();
		if (GameManager.Instance.TryBeginVictory())
		{
			StartCoroutine(ShowWinScreen(death));
		}
	}

	private IEnumerator ShowWinScreen(AnimancerState death)
	{
		float showAt = Time.time + _winDelay;
		yield return null;
		// You can die before you win
		BulletManager.Instance.ClearAllBullets();
		yield return death;
		if (death.IsInterrupted)
		{
			yield break;
		}

		_boss.gameObject.SetActive(false);
		while (Time.time < showAt)
		{
			yield return null;
		}

		_winScreen.SetActive(true);
		GameManager.Instance.FinishVictory();
	}
}
