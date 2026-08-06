using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000010 RID: 16
internal class BruteHealth : MobHealth
{
	// Token: 0x06000035 RID: 53 RVA: 0x00003CF4 File Offset: 0x00001EF4
	private void Start()
	{
		base.GetComponent<Animation>()[this.hitLight.name].layer = 3;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00003D20 File Offset: 0x00001F20
	public override void Die()
	{
		base.GetComponent<BruteAnimator>().enabled = false;
		base.GetComponent<AutonomousVehicle>().enabled = false;
		base.StartCoroutine(this.FallAndDie());
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00003D52 File Offset: 0x00001F52
	public override void OnHit()
	{
		base.GetComponent<Animation>().Play(this.hitLight.name);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00003D6C File Offset: 0x00001F6C
	private IEnumerator FallAndDie()
	{
		//ParticleEmitter emitter = this.alttanCikan.GetComponent("EllipsoidParticleEmitter") as ParticleEmitter;
		//if (emitter != null)
		{
			//emitter.emit = false;
		}
		base.GetComponent<Animation>().Play(this.dieAnimation.name);
		yield return new WaitForSeconds(this.dieAnimation.length);
		UnityEngine.Object rag = UnityEngine.Object.Instantiate(this.ragdoll, base.transform.position, base.transform.rotation);
		UnityEngine.Object.Destroy(rag, 3f);
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x04000077 RID: 119
	public GameObject ragdoll;

	// Token: 0x04000078 RID: 120
	public AnimationClip dieAnimation;

	// Token: 0x04000079 RID: 121
	public GameObject alttanCikan;

	// Token: 0x0400007A RID: 122
	public AnimationClip hitLight;

	// Token: 0x0400007B RID: 123
	public AnimationClip hitStrong;
}
