using System;
using UnityEngine;

// Token: 0x0200000D RID: 13
public class BossHealth : MobHealth
{
	// Token: 0x0600002A RID: 42 RVA: 0x00003744 File Offset: 0x00001944
	public override void Die()
	{
		base.GetComponent<BossAnimator>().enabled = false;
		base.GetComponent<Animation>().Play(this.death.name);
		base.GetComponent<BossDriver>().State = BossDriver.BossState.Dead;
		UnityEngine.Object.Destroy(base.GetComponent<Rigidbody>());
		UnityEngine.Object.Destroy(base.gameObject, 3f);
		HUDGUI hudgui = UnityEngine.Object.FindObjectOfType(typeof(HUDGUI)) as HUDGUI;
		if (hudgui != null)
		{
			hudgui.AddPoints(1000);
		}
	}

	// Token: 0x0600002B RID: 43 RVA: 0x000037C7 File Offset: 0x000019C7
	public override void OnHit()
	{
	}

	// Token: 0x04000063 RID: 99
	public AnimationClip death;
}
