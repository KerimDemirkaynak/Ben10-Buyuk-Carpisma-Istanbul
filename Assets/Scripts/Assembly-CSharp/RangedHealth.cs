using System;
using UnityEngine;

// Token: 0x0200004B RID: 75
internal class RangedHealth : MobHealth
{
	// Token: 0x06000132 RID: 306 RVA: 0x00009078 File Offset: 0x00007278
	private void Start()
	{
		base.GetComponent<Animation>()[this.hitLight.name].layer = 3;
	}

	// Token: 0x06000133 RID: 307 RVA: 0x000090A4 File Offset: 0x000072A4
	public override void Die()
	{
		UnityEngine.Object.Instantiate(this.ragdoll, base.transform.position, base.transform.rotation);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x000090DE File Offset: 0x000072DE
	public override void OnHit()
	{
		base.GetComponent<Animation>().Play(this.hitLight.name);
	}

	// Token: 0x040001D6 RID: 470
	public GameObject ragdoll;

	// Token: 0x040001D7 RID: 471
	public AnimationClip hitLight;

	// Token: 0x040001D8 RID: 472
	public AnimationClip hitStrong;
}
