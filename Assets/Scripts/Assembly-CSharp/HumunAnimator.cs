using System;
using System.Linq;
using UnityEngine;

// Token: 0x0200002B RID: 43
public class HumunAnimator : CharacterAnimatorBase
{
	// Token: 0x060000B3 RID: 179 RVA: 0x00006590 File Offset: 0x00004790
	public new void Start()
	{
		base.Start();
		base.GetComponent<Animation>()[this.punch.name].speed *= 1.3f;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00004C65 File Offset: 0x00002E65
	public new void Update()
	{
		base.Update();
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x000065CC File Offset: 0x000047CC
	public void PunchDamage(int phase)
	{
		Vector3 position;
		if (phase != 0)
		{
			if (phase != 1)
			{
				position = this.headTransform.position;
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
		UnityEngine.Object.Instantiate(this.hitParticle, position, Quaternion.identity);
		base.GetComponent<AudioSource>().PlayOneShot(this.punchSounds[UnityEngine.Random.Range(0, this.punchSounds.Length)]);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x0000671C File Offset: 0x0000491C
	public void ThrowProjectile(int phase)
	{
		Vector3 position;
		if (phase == 0)
		{
			position = this.rightHand.position;
			base.GetComponent<AudioSource>().PlayOneShot(this.rangeSounds[0]);
		}
		else
		{
			position = this.leftHand.position;
			base.GetComponent<AudioSource>().PlayOneShot(this.rangeSounds[1]);
		}
		UnityEngine.Object.Instantiate(this.projectilePrefab, position, base.transform.rotation);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x0000678C File Offset: 0x0000498C
	public void Combo1Damage()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.wideComboAudio);
		UnityEngine.Object.Instantiate(this.combo1Particle, base.transform.position + Vector3.up, Quaternion.identity);
		Ray ray = new Ray((this.leftHand.position + this.rightHand.position) * 0.5f, Vector3.down);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit))
		{
			UnityEngine.Object.Instantiate(this.kirik, raycastHit.point + Vector3.up * 0.01f, Quaternion.identity);
		}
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

	// Token: 0x060000B8 RID: 184 RVA: 0x000068A4 File Offset: 0x00004AA4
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

	// Token: 0x060000B9 RID: 185 RVA: 0x0000696C File Offset: 0x00004B6C
	public void ComboLong()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.longComboAudio);
		UnityEngine.Object.Instantiate(this.longComboPrefab, base.transform.position + Vector3.one * 0.01f, base.transform.rotation);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x000069C0 File Offset: 0x00004BC0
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

	// Token: 0x04000129 RID: 297
	public bool drawGizmos;

	// Token: 0x0400012A RID: 298
	public float combo2Range;

	// Token: 0x0400012B RID: 299
	public int combo2Damage;

	// Token: 0x0400012C RID: 300
	public GameObject combo1Particle;

	// Token: 0x0400012D RID: 301
	public float combo1Range;

	// Token: 0x0400012E RID: 302
	public int combo1Damage;

	// Token: 0x0400012F RID: 303
	public GameObject longComboPrefab;

	// Token: 0x04000130 RID: 304
	public AudioClip[] rangeSounds;

	// Token: 0x04000131 RID: 305
	public Transform headTransform;

	// Token: 0x04000132 RID: 306
	public GameObject kirik;

	// Token: 0x04000133 RID: 307
	public AudioClip longComboAudio;

	// Token: 0x04000134 RID: 308
	public AudioClip wideComboAudio;
}
