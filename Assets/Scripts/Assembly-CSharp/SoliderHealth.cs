using System;
using UnityEngine;

// Token: 0x02000058 RID: 88
internal class SoliderHealth : MobHealth
{
	// Token: 0x06000172 RID: 370 RVA: 0x0000A9AC File Offset: 0x00008BAC
	public override void Die()
	{
		base.GetComponent<BruteAnimator>().enabled = false;
		base.GetComponent<Animation>().Play(this.deathAnimation.name);
		UnityEngine.Object.Destroy(base.GetComponent<Rigidbody>());
		UnityEngine.Object.Destroy(base.gameObject, 3f);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x000037C7 File Offset: 0x000019C7
	public override void OnHit()
	{
	}

	// Token: 0x04000234 RID: 564
	public AnimationClip deathAnimation;
}
