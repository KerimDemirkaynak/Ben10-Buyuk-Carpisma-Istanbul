using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
public class Ben10 : MonoBehaviour
{
	// Token: 0x06000013 RID: 19 RVA: 0x00002E56 File Offset: 0x00001056
	public void PartikulBaslat()
	{
		//this.partikul.particleEmitter.emit = true;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002E6C File Offset: 0x0000106C
	public void YokolGetir()
	{
		if (this.playerRenderer != null)
		{
			this.playerRenderer.enabled = true;
		}
		if (this.player != null)
		{
			this.player.SetActiveRecursively(true);
		}
		//this.partikul.particleEmitter.emit = false;
		//this.partikul.GetComponent<ParticleAnimator>().autodestruct = true;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000039 RID: 57
	public GameObject partikul;

	// Token: 0x0400003A RID: 58
	public Renderer playerRenderer;

	// Token: 0x0400003B RID: 59
	public GameObject player;
}
