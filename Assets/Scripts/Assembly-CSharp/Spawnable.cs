using System;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class Spawnable : MonoBehaviour
{
	// Token: 0x0600017E RID: 382 RVA: 0x0000AEBC File Offset: 0x000090BC
	public void Start()
	{
		if (this.manager != null)
		{
			return;
		}
		Debug.LogError("Can't find spawn manager.");
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000AEEC File Offset: 0x000090EC
	public void OnDestroy()
	{
		if (this.manager != null)
		{
			this.manager.OnMobDeath(base.gameObject);
		}
		if (this.hud != null)
		{
			this.hud.AddPoints(this.kazandirdigiPuan);
		}
	}

	// Token: 0x0400024E RID: 590
	public SpawnManager manager;

	// Token: 0x0400024F RID: 591
	public HUDGUI hud;

	// Token: 0x04000250 RID: 592
	public int kazandirdigiPuan = 1;
}
