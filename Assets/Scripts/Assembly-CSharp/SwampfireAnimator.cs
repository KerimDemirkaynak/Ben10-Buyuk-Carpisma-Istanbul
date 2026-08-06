using System;
using System.Linq;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class SwampfireAnimator : CharacterAnimatorBase
{
	// Token: 0x06000181 RID: 385 RVA: 0x00004C5D File Offset: 0x00002E5D
	public new void Start()
	{
		base.Start();
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000AF58 File Offset: 0x00009158
	public new void Update()
	{
		base.Update();
		//this.footstepDust.emit = ((double)base.GetComponent<Rigidbody>().velocity.magnitude > 0.2); HATALI 
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000AF98 File Offset: 0x00009198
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

	// Token: 0x06000184 RID: 388 RVA: 0x0000B0E0 File Offset: 0x000092E0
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

	// Token: 0x06000185 RID: 389 RVA: 0x0000B224 File Offset: 0x00009424
	public void ThrowProjectile(int phase)
	{
		Vector3 position;
		if (phase != 0)
		{
			if (phase != 1)
			{
				position = (this.leftHand.position + this.rightHand.position) * 0.5f;
			}
			else
			{
				position = this.leftHand.position;
			}
		}
		else
		{
			position = this.rightHand.position;
		}
		UnityEngine.Object.Instantiate((phase != 2) ? this.projectilePrefab : this.bigFireball, position, Quaternion.LookRotation(base.transform.forward));
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000B2C4 File Offset: 0x000094C4
	public void ComboWide(int init)
	{
		UnityEngine.Object.Instantiate((init != 0) ? this.comboWideMainPrefab : this.comboWideInitPrefab, base.transform.position, Quaternion.identity);
		if (init == 0)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.comboWideRadius, 1 << LayerMask.NameToLayer("Mob"));
		if (array == null || array.Length <= 0)
		{
			return;
		}
		foreach (Collider collider in array)
		{
			collider.GetComponent<MobHealth>().Damage(this.comboWideDamage);
		}
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000B368 File Offset: 0x00009568
	public void ComboLong()
	{
		UnityEngine.Object.Instantiate(this.comboLongPrefab, base.transform.position, base.transform.rotation);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000B398 File Offset: 0x00009598
	public void ComboFront()
	{
		UnityEngine.Object.Instantiate(this.comboFrontPrefab, base.transform.position + base.transform.forward * 1.5f, Quaternion.identity);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000B3DC File Offset: 0x000095DC
	public void OnDrawGizmosSelected()
	{
		if (!this.drawGizmos)
		{
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(this.leftHand.position, this.punchRadius);
		Gizmos.DrawWireSphere(this.rightHand.position, this.punchRadius);
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(this.leftToe.position, this.kickRadius);
		Gizmos.DrawWireSphere(this.rightToe.position, this.kickRadius);
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, this.comboWideRadius);
	}

	// Token: 0x04000251 RID: 593
	public GameObject bigFireball;

	// Token: 0x04000252 RID: 594
	public GameObject comboWideInitPrefab;

	// Token: 0x04000253 RID: 595
	public GameObject comboWideMainPrefab;

	// Token: 0x04000254 RID: 596
	public GameObject comboLongPrefab;

	// Token: 0x04000255 RID: 597
	public GameObject comboFrontPrefab;

	// Token: 0x04000256 RID: 598
	public float comboWideRadius = 5f;

	// Token: 0x04000257 RID: 599
	public int comboWideDamage = 20;

	// Token: 0x04000258 RID: 600
	public ParticleSystem footstepDust;

	// Token: 0x04000259 RID: 601
	public bool drawGizmos;
}
