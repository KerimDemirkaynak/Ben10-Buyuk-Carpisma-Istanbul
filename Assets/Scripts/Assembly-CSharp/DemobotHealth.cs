using System;
using UnityEngine;

// Token: 0x02000018 RID: 24
internal class DemobotHealth : MobHealth
{
	// Token: 0x06000055 RID: 85 RVA: 0x00004530 File Offset: 0x00002730
	public override void Die()
	{
		UnityEngine.Object.Instantiate(this.explosion, base.transform.position, base.transform.rotation);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x000037C7 File Offset: 0x000019C7
	public override void OnHit()
	{
	}

	// Token: 0x040000A7 RID: 167
	public GameObject explosion;
}
