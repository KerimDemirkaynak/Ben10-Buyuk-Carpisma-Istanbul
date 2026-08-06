using System;
using System.Linq;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class EchoAnimator : CharacterAnimatorBase
{
	// Token: 0x06000066 RID: 102 RVA: 0x00004C5D File Offset: 0x00002E5D
	public new void Start()
	{
		base.Start();
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00004C65 File Offset: 0x00002E65
	public new void Update()
	{
		base.Update();
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00004C70 File Offset: 0x00002E70
	public void PunchDamage(int phase)
	{
		Collider[] array = Physics.OverlapSphere((phase != 1) ? this.rightHand.position : this.leftHand.position, this.punchRadius, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (MobHealth mobHealth in from col in array
			select col.GetComponent<MobHealth>() into hp
			where hp != null
			select hp)
			{
				mobHealth.Damage(this.punchDamage);
			}
			UnityEngine.Object.Instantiate(this.hitParticle, (phase != 1) ? this.rightHand.position : this.leftHand.position, Quaternion.identity);
			base.GetComponent<AudioSource>().PlayOneShot(this.punchSounds[UnityEngine.Random.Range(0, this.punchSounds.Length)]);
		}
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00004DB8 File Offset: 0x00002FB8
	public void KickDamage(int phase)
	{
		Collider[] array = Physics.OverlapSphere((phase != 0) ? this.rightToe.position : this.leftToe.position, this.kickRadius, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (MobHealth mobHealth in from col in array
			select col.GetComponent<MobHealth>() into hp
			where hp != null
			select hp)
			{
				mobHealth.Damage(this.kickDamage);
			}
			UnityEngine.Object.Instantiate(this.hitParticle, (phase != 0) ? this.rightToe.position : this.leftToe.position, Quaternion.identity);
			base.GetComponent<AudioSource>().PlayOneShot(this.punchSounds[UnityEngine.Random.Range(0, this.punchSounds.Length)]);
		}
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00004EFC File Offset: 0x000030FC
	public void ThrowDisk(int phase)
	{
		Vector3 position;
		if (phase != 1)
		{
			if (phase != 2)
			{
				position = this.rightHand.position;
			}
			else
			{
				position = (this.leftHand.position + this.rightHand.position) * 0.5f;
			}
		}
		else
		{
			position = this.leftHand.position;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(this.projectilePrefab, position, Quaternion.LookRotation(base.transform.forward)) as GameObject;
		if (gameObject != null)
		{
			gameObject.GetComponent<EchoProjectile>().direction = base.transform.forward;
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00004FB0 File Offset: 0x000031B0
	public void Combo1Damage()
	{
		UnityEngine.Object.Instantiate(this.combo1Particle, base.transform.position + Vector3.up, Quaternion.identity);
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.combo1Range, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (Collider collider in array)
			{
				collider.GetComponent<MobHealth>().Damage(this.combo1Damage);
			}
		}
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00005044 File Offset: 0x00003244
	public void Combo2Damage()
	{
		Vector3 position = (this.leftHand.position + this.rightHand.position) * 0.5f;
		Collider[] array = Physics.OverlapSphere(position, this.combo2Range, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (Collider collider in array)
			{
				collider.GetComponent<MobHealth>().Damage(this.combo2Damage);
			}
			UnityEngine.Object.Instantiate(this.hitParticle, (this.leftHand.position + this.rightHand.position) * 0.5f, Quaternion.identity);
		}
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00005108 File Offset: 0x00003308
	public void Combo3Spawn()
	{
		UnityEngine.Object.Instantiate(this.combo3Prefab, base.transform.position + Vector3.up * 1.3f + base.transform.forward, base.transform.rotation);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x0000515C File Offset: 0x0000335C
	public void OnDrawGizmosSelected()
	{
		if (!this.drawGizmos)
		{
			return;
		}
		Gizmos.color = Color.red;
		if (this.leftHand != null)
		{
			Gizmos.DrawWireSphere(this.leftHand.position, this.punchRadius);
		}
		if (this.rightHand != null)
		{
			Gizmos.DrawWireSphere(this.rightHand.position, this.punchRadius);
		}
		Gizmos.color = Color.blue;
		if (this.leftToe != null)
		{
			Gizmos.DrawWireSphere(this.leftToe.position, this.kickRadius);
		}
		if (this.rightToe != null)
		{
			Gizmos.DrawWireSphere(this.rightToe.position, this.kickRadius);
		}
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(base.transform.position, this.combo1Range);
	}

	// Token: 0x040000C9 RID: 201
	public float combo1Range = 5f;

	// Token: 0x040000CA RID: 202
	public int combo1Damage = 10;

	// Token: 0x040000CB RID: 203
	public GameObject combo1Particle;

	// Token: 0x040000CC RID: 204
	public float combo2Range = 1f;

	// Token: 0x040000CD RID: 205
	public int combo2Damage = 50;

	// Token: 0x040000CE RID: 206
	public GameObject combo3Prefab;

	// Token: 0x040000CF RID: 207
	public bool drawGizmos;
}
