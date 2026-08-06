using System;
using System.Linq;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class RathAnimator : CharacterAnimatorBase
{
	// Token: 0x0600013F RID: 319 RVA: 0x00009510 File Offset: 0x00007710
	public new void Start()
	{
		base.Start();
		base.GetComponent<Animation>()[this.kick.name].speed *= 1.2f;
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00004C65 File Offset: 0x00002E65
	public new void Update()
	{
		base.Update();
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000954C File Offset: 0x0000774C
	public void PunchDamage(int phase)
	{
		Vector3 position;
		if (phase != 0)
		{
			if (phase != 1)
			{
				position = (this.rightHand.position + this.leftHand.position) * 0.5f;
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
		Collider[] array = Physics.OverlapSphere(position, this.punchRadius, 1 << LayerMask.NameToLayer("Mob"));
		if (array == null || array.Length <= 0)
		{
			return;
		}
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

	// Token: 0x06000142 RID: 322 RVA: 0x000096D8 File Offset: 0x000078D8
	public void ThrowProjectile(int phase)
	{
		Vector3 position;
		if (phase != 0)
		{
			if (phase != 1)
			{
				position = this.headTransform.position;
				base.GetComponent<AudioSource>().PlayOneShot(this.rangeSounds[2]);
			}
			else
			{
				position = this.leftHand.position;
				position.y = base.transform.position.y;
				base.GetComponent<AudioSource>().PlayOneShot(this.rangeSounds[1]);
			}
		}
		else
		{
			position = this.rightHand.position;
			position.y = base.transform.position.y;
			base.GetComponent<AudioSource>().PlayOneShot(this.rangeSounds[0]);
		}
		if (phase == 2)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(this.rathTorus, position, base.transform.rotation) as GameObject;
			if (gameObject != null)
			{
				gameObject.GetComponent<RathTorusProjectile>().direction = base.transform.forward;
			}
		}
		else
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(this.projectilePrefab, position, base.transform.rotation) as GameObject;
			if (gameObject != null)
			{
				gameObject.GetComponent<RathProjectile>().direction = base.transform.forward;
			}
		}
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00009824 File Offset: 0x00007A24
	public void KickDamage(int phase)
	{
		Collider[] array = Physics.OverlapSphere((phase != 0) ? this.leftToe.position : this.rightToe.position, this.kickRadius, 1 << LayerMask.NameToLayer("Mob"));
		if (array == null || array.Length <= 0)
		{
			return;
		}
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

	// Token: 0x06000144 RID: 324 RVA: 0x0000996C File Offset: 0x00007B6C
	public void Combo1Damage()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.comboWideRoar);
		UnityEngine.Object.Instantiate(this.combo1Particle, base.transform.position + Vector3.up, Quaternion.identity);
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.combo1Range, 1 << LayerMask.NameToLayer("Mob"));
		if (array == null || array.Length <= 0)
		{
			return;
		}
		foreach (Collider collider in array)
		{
			collider.GetComponent<MobHealth>().Damage(this.combo1Damage);
		}
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00009A14 File Offset: 0x00007C14
	public void Combo2Damage()
	{
		Vector3 position = (this.leftHand.position + this.rightHand.position) * 0.5f;
		Collider[] array = Physics.OverlapSphere(position, this.combo2Range, 1 << LayerMask.NameToLayer("Mob"));
		if (array == null || array.Length <= 0)
		{
			return;
		}
		foreach (Collider collider in array)
		{
			collider.GetComponent<MobHealth>().Damage(this.combo2Damage);
		}
		UnityEngine.Object.Instantiate(this.hitParticle, (this.leftHand.position + this.rightHand.position) * 0.5f, Quaternion.identity);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00009ADC File Offset: 0x00007CDC
	public void LongComboSpawn()
	{
		UnityEngine.Object.Instantiate(this.longComboPrefab, this.headTransform.position, base.transform.rotation);
		base.GetComponent<AudioSource>().PlayOneShot(this.comboLongRoar);
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00009B1C File Offset: 0x00007D1C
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
	}

	// Token: 0x040001ED RID: 493
	public bool drawGizmos;

	// Token: 0x040001EE RID: 494
	public float combo2Range;

	// Token: 0x040001EF RID: 495
	public int combo2Damage;

	// Token: 0x040001F0 RID: 496
	public GameObject combo1Particle;

	// Token: 0x040001F1 RID: 497
	public float combo1Range;

	// Token: 0x040001F2 RID: 498
	public int combo1Damage;

	// Token: 0x040001F3 RID: 499
	public GameObject longComboPrefab;

	// Token: 0x040001F4 RID: 500
	public Transform headTransform;

	// Token: 0x040001F5 RID: 501
	public GameObject rathTorus;

	// Token: 0x040001F6 RID: 502
	public AudioClip[] rangeSounds;

	// Token: 0x040001F7 RID: 503
	public AudioClip comboLongRoar;

	// Token: 0x040001F8 RID: 504
	public AudioClip comboWideRoar;
}
