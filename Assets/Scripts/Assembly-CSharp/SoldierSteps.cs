using System;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class SoldierSteps : MonoBehaviour
{
	// Token: 0x06000170 RID: 368 RVA: 0x0000A97C File Offset: 0x00008B7C
	public void SesCal()
	{
		if (this.ses != null)
		{
			base.GetComponent<AudioSource>().PlayOneShot(this.ses);
		}
	}

	// Token: 0x04000233 RID: 563
	public AudioClip ses;
}
