using System;
using System.Collections;
using System.Linq;
using UnityEngine;

// Token: 0x0200006E RID: 110
public class TalesCharacterAnimator : MonoBehaviour
{
	// Token: 0x1700001B RID: 27
	// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000D3F3 File Offset: 0x0000B5F3
	// (set) Token: 0x060001CA RID: 458 RVA: 0x0000D3FB File Offset: 0x0000B5FB
	private TalesCharacterAnimator.AttackState State
	{
		get
		{
			return this._state;
		}
		set
		{
			this._state = value;
			this._lastWentStart = 0f;
		}
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000D410 File Offset: 0x0000B610
	public void Start()
	{
		this._body = base.GetComponent<Rigidbody>();
		this._lastOrder = this.comboInterval;
		base.GetComponent<Animation>()[this.tokatAnimation.name].layer = 1;
		base.GetComponent<Animation>()[this.tekmeAnimation.name].layer = 1;
		base.GetComponent<Animation>()[this.rangedAnimation.name].layer = 1;
		base.GetComponent<Animation>()[this.kazikAnimation.name].layer = 3;
		base.GetComponent<Animation>()[this.tekilYakmaAnimation.name].layer = 3;
		base.GetComponent<Animation>()[this.halkaYakmaAnimation.name].layer = 3;
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
	public void Update()
	{
		if (this._superCombo)
		{
			return;
		}
		if (this.State == TalesCharacterAnimator.AttackState.Start && this._lastWentStart > 2f)
		{
			this.MyReset();
		}
		this._lastWentStart += Time.deltaTime;
		base.GetComponent<Animation>()[this.runAnimation.name].speed = this._body.velocity.magnitude * this.runAnimationSpeed;
		if (!base.GetComponent<Animation>().IsPlaying(this.tokatAnimation.name) && !base.GetComponent<Animation>().IsPlaying(this.tekmeAnimation.name) && !base.GetComponent<Animation>().IsPlaying(this.rangedAnimation.name))
		{
			base.GetComponent<Animation>().CrossFade((this._body.velocity.magnitude > 0.2f) ? this.runAnimation.name : this.idleAnimation.name);
		}
		this._lastOrder += Time.deltaTime;
		if (Input.GetButtonUp("Fire1"))
		{
			this._lastOrder = 0f;
			this._nextAttack = TalesCharacterAnimator.AttackType.Tokat;
		}
		else if (Input.GetButtonUp("Fire2"))
		{
			this._lastOrder = 0f;
			this._nextAttack = TalesCharacterAnimator.AttackType.Tekme;
		}
		else if (Input.GetButtonUp("Fire3"))
		{
			this._lastOrder = 0f;
			this._nextAttack = TalesCharacterAnimator.AttackType.Ranged;
		}
		else if (this._lastOrder > this.comboInterval)
		{
			this._nextAttack = TalesCharacterAnimator.AttackType.None;
		}
		if (this.State != TalesCharacterAnimator.AttackState.Idle || base.GetComponent<Animation>().IsPlaying(this.tokatAnimation.name) || base.GetComponent<Animation>().IsPlaying(this.tekmeAnimation.name) || base.GetComponent<Animation>().IsPlaying(this.rangedAnimation.name))
		{
			return;
		}
		switch (this._nextAttack)
		{
		case TalesCharacterAnimator.AttackType.Tokat:
			this._currentAttack = TalesCharacterAnimator.AttackType.Tokat;
			base.GetComponent<Animation>().Play(this.tokatAnimation.name);
			break;
		case TalesCharacterAnimator.AttackType.Tekme:
			this._currentAttack = TalesCharacterAnimator.AttackType.Tekme;
			base.GetComponent<Animation>().Play(this.tekmeAnimation.name);
			break;
		case TalesCharacterAnimator.AttackType.Ranged:
			this._currentAttack = TalesCharacterAnimator.AttackType.Ranged;
			base.GetComponent<Animation>().Play(this.rangedAnimation.name);
			break;
		default:
			return;
		}
		this.State = TalesCharacterAnimator.AttackState.Start;
		base.GetComponent<TalesFreeMovementMotor>().shouldStop = true;
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000D78C File Offset: 0x0000B98C
	private string GetAnimationName(TalesCharacterAnimator.AttackType type)
	{
		switch (type)
		{
		case TalesCharacterAnimator.AttackType.Tokat:
			return this.tokatAnimation.name;
		case TalesCharacterAnimator.AttackType.Tekme:
			return this.tekmeAnimation.name;
		case TalesCharacterAnimator.AttackType.Ranged:
			return this.rangedAnimation.name;
		default:
			return string.Empty;
		}
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000D7E0 File Offset: 0x0000B9E0
	public void AnimationEvent(TalesCharacterAnimator.AttackState state)
	{
		this._queue.Add(this._currentAttack);
		int num = this._queue.IsCombo();
		if (num != 0)
		{
			Debug.Log("Combo!");
			switch (num)
			{
			case 1:
				base.StartCoroutine(this.SuperCombo(this.kazikAnimation.name));
				break;
			case 2:
				base.StartCoroutine(this.SuperCombo(this.tekilYakmaAnimation.name));
				break;
			case 3:
				base.StartCoroutine(this.SuperCombo(this.halkaYakmaAnimation.name));
				break;
			}
		}
		else
		{
			switch (state)
			{
			case TalesCharacterAnimator.AttackState.Did1:
				switch (this._currentAttack)
				{
				case TalesCharacterAnimator.AttackType.Tokat:
				{
					base.GetComponent<Animation>().Rewind(this.tekmeAnimation.name);
					base.GetComponent<Animation>().Rewind(this.rangedAnimation.name);
					Collider[] array = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
					foreach (Collider collider in array)
					{
						if (collider.GetComponent<DummyHealth>() != null)
						{
							collider.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
						}
						MobHealth component = collider.GetComponent<MobHealth>();
						if (component != null)
						{
							component.Damage(this.tokatDamage);
						}
					}
					if (array.Length > 0)
					{
						UnityEngine.Object.Instantiate(this.hitSparkle, this.rightHand.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					break;
				}
				case TalesCharacterAnimator.AttackType.Tekme:
				{
					base.GetComponent<Animation>().Rewind(this.tokatAnimation.name);
					base.GetComponent<Animation>().Rewind(this.rangedAnimation.name);
					Collider[] array3 = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
					foreach (Collider collider2 in array3)
					{
						if (collider2.GetComponent<DummyHealth>() != null)
						{
							collider2.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
						}
						MobHealth component2 = collider2.GetComponent<MobHealth>();
						if (component2 != null)
						{
							component2.Damage(this.tekmeDamage);
						}
					}
					if (array3.Length > 0)
					{
						UnityEngine.Object.Instantiate(this.hitSparkle, this.rightToe.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					break;
				}
				case TalesCharacterAnimator.AttackType.Ranged:
					base.GetComponent<Animation>().Rewind(this.tekmeAnimation.name);
					base.GetComponent<Animation>().Rewind(this.tokatAnimation.name);
					UnityEngine.Object.Instantiate(this.fireball, this.rightHand.position, base.transform.rotation);
					break;
				}
				if (this._lastOrder > this.comboInterval)
				{
					this.MyReset();
				}
				else
				{
					this._currentAttack = this._nextAttack;
					base.GetComponent<Animation>().CrossFade(this.GetAnimationName(this._nextAttack));
				}
				break;
			case TalesCharacterAnimator.AttackState.Did2:
				switch (this._currentAttack)
				{
				case TalesCharacterAnimator.AttackType.Tokat:
				{
					base.GetComponent<Animation>().Rewind(this.tekmeAnimation.name);
					base.GetComponent<Animation>().Rewind(this.rangedAnimation.name);
					Collider[] array5 = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
					foreach (Collider collider3 in array5)
					{
						if (collider3.GetComponent<DummyHealth>() != null)
						{
							collider3.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
						}
						MobHealth component3 = collider3.GetComponent<MobHealth>();
						if (component3 != null)
						{
							component3.Damage(this.tokatDamage);
						}
						UnityEngine.Object.Instantiate(this.hitSparkle, this.leftHand.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					if (array5.Length > 0)
					{
						UnityEngine.Object.Instantiate(this.hitSparkle, this.leftHand.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					break;
				}
				case TalesCharacterAnimator.AttackType.Tekme:
				{
					base.GetComponent<Animation>().Rewind(this.tokatAnimation.name);
					base.GetComponent<Animation>().Rewind(this.rangedAnimation.name);
					Collider[] array7 = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
					foreach (Collider collider4 in array7)
					{
						if (collider4.GetComponent<DummyHealth>() != null)
						{
							collider4.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
						}
						MobHealth component4 = collider4.GetComponent<MobHealth>();
						if (component4 != null)
						{
							component4.Damage(this.tekmeDamage);
						}
						UnityEngine.Object.Instantiate(this.hitSparkle, this.leftToe.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					if (array7.Length > 0)
					{
						UnityEngine.Object.Instantiate(this.hitSparkle, this.leftToe.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					break;
				}
				case TalesCharacterAnimator.AttackType.Ranged:
					base.GetComponent<Animation>().Rewind(this.tekmeAnimation.name);
					base.GetComponent<Animation>().Rewind(this.tokatAnimation.name);
					UnityEngine.Object.Instantiate(this.fireball, this.leftHand.position, base.transform.rotation);
					break;
				}
				if (this._lastOrder > this.comboInterval)
				{
					this.MyReset();
				}
				else
				{
					this._currentAttack = this._nextAttack;
					base.GetComponent<Animation>().CrossFade(this.GetAnimationName(this._nextAttack));
				}
				break;
			case TalesCharacterAnimator.AttackState.Did3:
				switch (this._currentAttack)
				{
				case TalesCharacterAnimator.AttackType.Tokat:
				{
					base.GetComponent<Animation>().Rewind(this.tekmeAnimation.name);
					base.GetComponent<Animation>().Rewind(this.rangedAnimation.name);
					Collider[] array9 = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
					foreach (Collider collider5 in array9)
					{
						if (collider5.GetComponent<DummyHealth>() != null)
						{
							collider5.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
						}
						MobHealth component5 = collider5.GetComponent<MobHealth>();
						if (component5 != null)
						{
							component5.Damage(this.tokatDamage);
						}
					}
					if (array9.Length > 0)
					{
						UnityEngine.Object.Instantiate(this.hitSparkle, (this.leftHand.position + this.rightHand.position) / 2f, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					break;
				}
				case TalesCharacterAnimator.AttackType.Tekme:
				{
					base.GetComponent<Animation>().Rewind(this.tokatAnimation.name);
					base.GetComponent<Animation>().Rewind(this.rangedAnimation.name);
					Collider[] array11 = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
					foreach (Collider collider6 in array11)
					{
						if (collider6.GetComponent<DummyHealth>() != null)
						{
							collider6.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
						}
						MobHealth component6 = collider6.GetComponent<MobHealth>();
						if (component6 != null)
						{
							component6.Damage(this.tekmeDamage);
						}
					}
					if (array11.Length > 0)
					{
						UnityEngine.Object.Instantiate(this.hitSparkle, this.leftToe.position, Quaternion.identity);
						base.GetComponent<AudioSource>().PlayOneShot(this.tokatSesi[UnityEngine.Random.Range(0, this.tokatSesi.Length)]);
					}
					break;
				}
				case TalesCharacterAnimator.AttackType.Ranged:
					base.GetComponent<Animation>().Rewind(this.tekmeAnimation.name);
					base.GetComponent<Animation>().Rewind(this.tokatAnimation.name);
					UnityEngine.Object.Instantiate(this.fireballBuyuk, (this.leftHand.position + this.rightHand.position) * 0.5f, base.transform.rotation);
					break;
				}
				this.MyReset();
				break;
			}
		}
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000E1C8 File Offset: 0x0000C3C8
	private IEnumerator SuperCombo(string animationName)
	{
		this.MyReset();
		this.State = TalesCharacterAnimator.AttackState.Start;
		this._superCombo = true;
		base.GetComponent<TalesFreeMovementMotor>().shouldStop = true;
		base.GetComponent<Animation>().CrossFade(animationName);
		yield return new WaitForSeconds(base.GetComponent<Animation>()[animationName].length);
		this._superCombo = false;
		base.GetComponent<TalesFreeMovementMotor>().shouldStop = false;
		this.State = TalesCharacterAnimator.AttackState.Idle;
		yield break;
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
	private void MyReset()
	{
		base.GetComponent<Animation>().CrossFade("idle", 0.2f, PlayMode.StopAll);
		this.State = TalesCharacterAnimator.AttackState.Idle;
		base.GetComponent<TalesFreeMovementMotor>().shouldStop = false;
		this._queue.Reset();
		this._superCombo = false;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000E23C File Offset: 0x0000C43C
	public void KazikCikar()
	{
		UnityEngine.Object.Instantiate(this.kazikPrefab, base.transform.position, base.transform.rotation);
		base.GetComponent<AudioSource>().PlayOneShot(this.kazikSes);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000E27C File Offset: 0x0000C47C
	public void AdamYak()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.adamYakSes);
		UnityEngine.Object.Instantiate(this.tekilAtesPrefab, base.transform.position + base.transform.forward * 2f, Quaternion.identity);
		Collider[] source = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
		foreach (MobHealth mobHealth in from col in source
		select col.GetComponent<MobHealth>() into hp
		where hp != null
		select hp)
		{
			mobHealth.Damage(this.adamYakDamage);
		}
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0000E390 File Offset: 0x0000C590
	public void AtesKus()
	{
		UnityEngine.Object.Instantiate(this.atesKusPrefab, base.transform.position + base.transform.up, Quaternion.identity);
		this.AtesKusZararVer();
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000E3D0 File Offset: 0x0000C5D0
	private void AtesKusZararVer()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.atesKusRange, 1 << LayerMask.NameToLayer("Mob"));
		foreach (Collider collider in array)
		{
			collider.GetComponent<Rigidbody>().AddExplosionForce(50f, base.transform.position, this.atesKusRange, 1f, ForceMode.Impulse);
			MobHealth component = collider.GetComponent<MobHealth>();
			if (component != null)
			{
				component.Damage(this.atesKusDamage);
			}
		}
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000E468 File Offset: 0x0000C668
	public void AtesKusmayaHazirlan()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.atesKusSes);
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(this.atesHazirlikPrefab, base.transform.position, Quaternion.identity), 2f);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000E4AC File Offset: 0x0000C6AC
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, this.atesKusRange);
	}

	// Token: 0x04000290 RID: 656
	public Transform attackPoint;

	// Token: 0x04000291 RID: 657
	public float radius = 1f;

	// Token: 0x04000292 RID: 658
	public float force = 5f;

	// Token: 0x04000293 RID: 659
	public float comboInterval = 0.2f;

	// Token: 0x04000294 RID: 660
	private float _lastOrder;

	// Token: 0x04000295 RID: 661
	private TalesCharacterAnimator.AttackState _state;

	// Token: 0x04000296 RID: 662
	public AnimationClip idleAnimation;

	// Token: 0x04000297 RID: 663
	public AnimationClip runAnimation;

	// Token: 0x04000298 RID: 664
	public AnimationClip tokatAnimation;

	// Token: 0x04000299 RID: 665
	public AnimationClip tekmeAnimation;

	// Token: 0x0400029A RID: 666
	public AnimationClip rangedAnimation;

	// Token: 0x0400029B RID: 667
	public AnimationClip kazikAnimation;

	// Token: 0x0400029C RID: 668
	public AnimationClip tekilYakmaAnimation;

	// Token: 0x0400029D RID: 669
	public AnimationClip halkaYakmaAnimation;

	// Token: 0x0400029E RID: 670
	public float runAnimationSpeed = 0.1f;

	// Token: 0x0400029F RID: 671
	public int tokatDamage = 5;

	// Token: 0x040002A0 RID: 672
	public int tekmeDamage = 5;

	// Token: 0x040002A1 RID: 673
	public float atesKusRange = 5f;

	// Token: 0x040002A2 RID: 674
	public int atesKusDamage = 40;

	// Token: 0x040002A3 RID: 675
	public int adamYakDamage = 100;

	// Token: 0x040002A4 RID: 676
	public Transform rightHand;

	// Token: 0x040002A5 RID: 677
	public Transform leftHand;

	// Token: 0x040002A6 RID: 678
	public Transform rightToe;

	// Token: 0x040002A7 RID: 679
	public Transform leftToe;

	// Token: 0x040002A8 RID: 680
	public GameObject fireball;

	// Token: 0x040002A9 RID: 681
	public GameObject fireballBuyuk;

	// Token: 0x040002AA RID: 682
	public GameObject hitSparkle;

	// Token: 0x040002AB RID: 683
	public GameObject kazikPrefab;

	// Token: 0x040002AC RID: 684
	public GameObject tekilAtesPrefab;

	// Token: 0x040002AD RID: 685
	public GameObject atesHazirlikPrefab;

	// Token: 0x040002AE RID: 686
	public GameObject atesKusPrefab;

	// Token: 0x040002AF RID: 687
	public AudioClip[] tokatSesi;

	// Token: 0x040002B0 RID: 688
	public AudioClip atesKusSes;

	// Token: 0x040002B1 RID: 689
	public AudioClip adamYakSes;

	// Token: 0x040002B2 RID: 690
	public AudioClip kazikSes;

	// Token: 0x040002B3 RID: 691
	private Rigidbody _body;

	// Token: 0x040002B4 RID: 692
	private TalesCharacterAnimator.AttackType _nextAttack;

	// Token: 0x040002B5 RID: 693
	private TalesCharacterAnimator.AttackType _currentAttack;

	// Token: 0x040002B6 RID: 694
	private readonly TalesCharacterAnimator.AttackQueue _queue = new TalesCharacterAnimator.AttackQueue();

	// Token: 0x040002B7 RID: 695
	private bool _superCombo;

	// Token: 0x040002B8 RID: 696
	private float _lastWentStart;

	// Token: 0x0200006F RID: 111
	public enum AttackState
	{
		// Token: 0x040002BC RID: 700
		Idle,
		// Token: 0x040002BD RID: 701
		Start,
		// Token: 0x040002BE RID: 702
		Did1,
		// Token: 0x040002BF RID: 703
		Did2,
		// Token: 0x040002C0 RID: 704
		Did3
	}

	// Token: 0x02000070 RID: 112
	[Serializable]
	public enum AttackType
	{
		// Token: 0x040002C2 RID: 706
		None,
		// Token: 0x040002C3 RID: 707
		Tokat,
		// Token: 0x040002C4 RID: 708
		Tekme,
		// Token: 0x040002C5 RID: 709
		Ranged
	}

	// Token: 0x02000071 RID: 113
	public class AttackQueue
	{
		// Token: 0x060001DA RID: 474 RVA: 0x0000E550 File Offset: 0x0000C750
		public void Add(TalesCharacterAnimator.AttackType att)
		{
			if (this._lastIndex == 4)
			{
				this.ShiftLeft();
				this._lastAttacks[this._lastIndex - 1] = att;
			}
			else
			{
				this._lastAttacks[this._lastIndex++] = att;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000E5A0 File Offset: 0x0000C7A0
		private void ShiftLeft()
		{
			for (int i = 0; i < 3; i++)
			{
				this._lastAttacks[i] = this._lastAttacks[i + 1];
			}
			this._lastAttacks[3] = TalesCharacterAnimator.AttackType.None;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000E5DC File Offset: 0x0000C7DC
		public int IsCombo()
		{
			for (int i = 0; i < 4; i++)
			{
				if (this._lastAttacks[i] != this._kazikCombo[i])
				{
					break;
				}
				if (i == 3)
				{
					return 1;
				}
			}
			for (int j = 0; j < 4; j++)
			{
				if (this._lastAttacks[j] != this._yakmaCombo[j])
				{
					break;
				}
				if (j == 3)
				{
					return 2;
				}
			}
			for (int k = 0; k < 4; k++)
			{
				if (this._lastAttacks[k] != this._halkaAtesCombo[k])
				{
					break;
				}
				if (k == 3)
				{
					return 3;
				}
			}
			return 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000E68C File Offset: 0x0000C88C
		public void Reset()
		{
			for (int i = 0; i < 4; i++)
			{
				this._lastAttacks[i] = TalesCharacterAnimator.AttackType.None;
			}
			this._lastIndex = 0;
		}

		// Token: 0x040002C6 RID: 710
		private const int ComboSize = 4;

		// Token: 0x040002C7 RID: 711
		private readonly TalesCharacterAnimator.AttackType[] _lastAttacks = new TalesCharacterAnimator.AttackType[4];

		// Token: 0x040002C8 RID: 712
		private int _lastIndex;

		// Token: 0x040002C9 RID: 713
		private readonly TalesCharacterAnimator.AttackType[] _kazikCombo = new TalesCharacterAnimator.AttackType[]
		{
			TalesCharacterAnimator.AttackType.Tekme,
			TalesCharacterAnimator.AttackType.Tekme,
			TalesCharacterAnimator.AttackType.Tokat,
			TalesCharacterAnimator.AttackType.Tokat
		};

		// Token: 0x040002CA RID: 714
		private readonly TalesCharacterAnimator.AttackType[] _yakmaCombo = new TalesCharacterAnimator.AttackType[]
		{
			TalesCharacterAnimator.AttackType.Tekme,
			TalesCharacterAnimator.AttackType.Tokat,
			TalesCharacterAnimator.AttackType.Tekme,
			TalesCharacterAnimator.AttackType.Tokat
		};

		// Token: 0x040002CB RID: 715
		private readonly TalesCharacterAnimator.AttackType[] _halkaAtesCombo = new TalesCharacterAnimator.AttackType[]
		{
			TalesCharacterAnimator.AttackType.Tokat,
			TalesCharacterAnimator.AttackType.Ranged,
			TalesCharacterAnimator.AttackType.Tekme,
			TalesCharacterAnimator.AttackType.Ranged
		};
	}
}
