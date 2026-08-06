using System;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class BruteAnimator : MonoBehaviour
{
	// Token: 0x0600002D RID: 45 RVA: 0x000037EE File Offset: 0x000019EE
	public void Start()
	{
		this._player = GameObject.Find("Player");
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00003800 File Offset: 0x00001A00
	public void Update()
	{
		switch (this.driver.State)
		{
		case MobState.Walk:
			if (this.attack != null)
			{
				base.GetComponent<Animation>().Rewind(this.attack.name);
			}
			base.GetComponent<Animation>()[this.run.name].speed = this.vehicle.LastAppliedVelocity.magnitude * this.runAnimationSpeedFactor;
			base.GetComponent<Animation>().CrossFade(this.run.name);
			break;
		case MobState.Attack:
			if (this.attack != null)
			{
				base.GetComponent<Animation>().CrossFade(this.attack.name);
			}
			break;
		case MobState.Airborne:
			base.GetComponent<Animation>().Stop();
			break;
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x000038E8 File Offset: 0x00001AE8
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

	// Token: 0x06000030 RID: 48 RVA: 0x0000396C File Offset: 0x00001B6C
	public void OnDrawGizmosSelected()
	{
		if (this.attackPoint == null)
		{
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(this.attackPoint.position, this.attackRadius);
	}

	// Token: 0x04000064 RID: 100
	public float runAnimationSpeedFactor = 1f;

	// Token: 0x04000065 RID: 101
	public AnimationClip run;

	// Token: 0x04000066 RID: 102
	public AnimationClip attack;

	// Token: 0x04000067 RID: 103
	public Transform attackPoint;

	// Token: 0x04000068 RID: 104
	public float attackRadius = 1f;

	// Token: 0x04000069 RID: 105
	public int damage = 5;

	// Token: 0x0400006A RID: 106
	public AudioClip[] hitSounds;

	// Token: 0x0400006B RID: 107
	public MobDriver driver;

	// Token: 0x0400006C RID: 108
	public AutonomousVehicle vehicle;

	// Token: 0x0400006D RID: 109
	private GameObject _player;
}
