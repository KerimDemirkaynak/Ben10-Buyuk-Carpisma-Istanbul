using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200003F RID: 63
public class NewRobotAnimator : MonoBehaviour
{
	// Token: 0x06000102 RID: 258 RVA: 0x00007B29 File Offset: 0x00005D29
	public void Start()
	{
		this._player = GameObject.Find("Player");
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00007B3C File Offset: 0x00005D3C
	public void Update()
	{
		switch (this.driver.State)
		{
		case MobState.Walk:
			foreach (AnimationClip animationClip in this.attacks)
			{
				base.GetComponent<Animation>().Rewind(animationClip.name);
			}
			base.GetComponent<Animation>()[this.run.name].speed = this.vehicle.LastAppliedVelocity.magnitude * this.runAnimationSpeedFactor;
			base.GetComponent<Animation>().CrossFade(this.run.name);
			break;
		case MobState.Attack:
			if (!this.IsAnyPlaying(this.attacks))
			{
				base.GetComponent<Animation>().CrossFade(this.attacks[UnityEngine.Random.Range(0, this.attacks.Length)].name);
			}
			break;
		case MobState.Airborne:
			base.GetComponent<Animation>().Stop();
			break;
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00007C3C File Offset: 0x00005E3C
	public void Punch()
	{
		if (Physics.OverlapSphere(this.attackPoint.position, this.attackRadius, 1 << LayerMask.NameToLayer("Player")) == null)
		{
			return;
		}
		this._player.GetComponent<HealthBase>().Hit(this.damage);
		if (this.hitSounds.Length > 0)
		{
			base.GetComponent<AudioSource>().PlayOneShot(this.hitSounds[UnityEngine.Random.Range(0, this.hitSounds.Length)], 0.5f);
		}
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00007CC0 File Offset: 0x00005EC0
	public void OnDrawGizmosSelected()
	{
		if (this.attackPoint == null)
		{
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(this.attackPoint.position, this.attackRadius);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00007CFF File Offset: 0x00005EFF
	private bool IsAnyPlaying(IEnumerable<AnimationClip> anims)
	{
		return anims.Any((AnimationClip an) => base.GetComponent<Animation>().IsPlaying(an.name));
	}

	// Token: 0x0400017D RID: 381
	public float runAnimationSpeedFactor = 1f;

	// Token: 0x0400017E RID: 382
	public AnimationClip run;

	// Token: 0x0400017F RID: 383
	public AnimationClip[] attacks;

	// Token: 0x04000180 RID: 384
	public Transform attackPoint;

	// Token: 0x04000181 RID: 385
	public float attackRadius = 1f;

	// Token: 0x04000182 RID: 386
	public int damage = 5;

	// Token: 0x04000183 RID: 387
	public AudioClip[] hitSounds;

	// Token: 0x04000184 RID: 388
	public MobDriver driver;

	// Token: 0x04000185 RID: 389
	public AutonomousVehicle vehicle;

	// Token: 0x04000186 RID: 390
	private GameObject _player;
}
