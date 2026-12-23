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
		if (GameManager.Instance.IsPlayerActive)
		{
			GameManager.Instance.LockPlayer();
			StartCoroutine(ShowWinScreen(death));
		}
	}

	private IEnumerator ShowWinScreen(AnimancerState death)
	{
		yield return null;
		BulletManager.Instance.ClearAllBullets();
		yield return death;
		if (!death.IsInterrupted)
		{
			_boss.gameObject.SetActive(false);
			_winScreen.SetActive(true);
		}
	}
}
