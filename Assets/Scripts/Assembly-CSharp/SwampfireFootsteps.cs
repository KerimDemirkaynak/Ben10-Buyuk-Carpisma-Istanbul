using System;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class SwampfireFootsteps : MonoBehaviour
{
	// Token: 0x0600018F RID: 399 RVA: 0x0000B484 File Offset: 0x00009684
	public void Step()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.steps[UnityEngine.Random.Range(0, this.steps.Length)]);
	}

	// Token: 0x0400025E RID: 606
	public AudioClip[] steps;
}
