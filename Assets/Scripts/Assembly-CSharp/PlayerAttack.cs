using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class PlayerAttack : MonoBehaviour
{
	// Token: 0x06000119 RID: 281 RVA: 0x00008554 File Offset: 0x00006754
	private void Start()
	{
		this._lastOrder = this.comboInterval;
		base.GetComponent<Animation>()[this.attack.name].layer = 1;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0000858C File Offset: 0x0000678C
	private void Update()
	{
		this._lastOrder += Time.deltaTime;
		if (Input.GetMouseButtonUp(0))
		{
			this._lastOrder = 0f;
		}
		if (this._lastOrder >= this.comboInterval || this._state != PlayerAttack.AttackState.Idle)
		{
			return;
		}
		this._state = PlayerAttack.AttackState.Start;
		base.GetComponent<Animation>().Play(this.attack.name);
		base.GetComponent<TalesRigidbodyThirdPersonController>().isMoveable = false;
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00008608 File Offset: 0x00006808
	public void AnimationEvent(PlayerAttack.AttackState state)
	{
		switch (state)
		{
		case PlayerAttack.AttackState.Did1:
		{
			Collider[] array = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
			foreach (Collider collider in array)
			{
				collider.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
				MobHealth component = collider.GetComponent<MobHealth>();
				if (component != null)
				{
					component.Damage(6);
				}
			}
			if (this._lastOrder > this.comboInterval)
			{
				this.MyReset();
			}
			break;
		}
		case PlayerAttack.AttackState.Did2:
		{
			Collider[] array = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
			foreach (Collider collider2 in array)
			{
				collider2.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
				MobHealth component2 = collider2.GetComponent<MobHealth>();
				if (component2 != null)
				{
					component2.Damage(6);
				}
			}
			if (this._lastOrder > this.comboInterval)
			{
				this.MyReset();
			}
			break;
		}
		case PlayerAttack.AttackState.Did3:
		{
			Collider[] array = Physics.OverlapSphere(this.attackPoint.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
			foreach (Collider collider3 in array)
			{
				collider3.GetComponent<Rigidbody>().AddRelativeForce(0f, this.force, -this.force, ForceMode.Impulse);
				MobHealth component3 = collider3.GetComponent<MobHealth>();
				if (component3 != null)
				{
					component3.Damage(6);
				}
			}
			this.MyReset();
			break;
		}
		}
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000087FC File Offset: 0x000069FC
	private void MyReset()
	{
		base.GetComponent<Animation>().CrossFade("idle", 0.1f, PlayMode.StopAll);
		this._state = PlayerAttack.AttackState.Idle;
		base.GetComponent<TalesRigidbodyThirdPersonController>().isMoveable = true;
	}

	// Token: 0x040001AC RID: 428
	public AnimationClip attack;

	// Token: 0x040001AD RID: 429
	public Transform attackPoint;

	// Token: 0x040001AE RID: 430
	public float radius = 1f;

	// Token: 0x040001AF RID: 431
	public float force = 5f;

	// Token: 0x040001B0 RID: 432
	public float comboInterval = 0.2f;

	// Token: 0x040001B1 RID: 433
	private float _lastOrder;

	// Token: 0x040001B2 RID: 434
	private PlayerAttack.AttackState _state;

	// Token: 0x02000045 RID: 69
	public enum AttackState
	{
		// Token: 0x040001B4 RID: 436
		Idle,
		// Token: 0x040001B5 RID: 437
		Start,
		// Token: 0x040001B6 RID: 438
		Did1,
		// Token: 0x040001B7 RID: 439
		Did2,
		// Token: 0x040001B8 RID: 440
		Did3
	}
}
