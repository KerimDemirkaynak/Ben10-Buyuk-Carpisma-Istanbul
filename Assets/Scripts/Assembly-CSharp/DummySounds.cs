using System;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class DummySounds : MonoBehaviour
{
	// Token: 0x0600005B RID: 91 RVA: 0x000045F2 File Offset: 0x000027F2
	private void Start()
	{
		this._audio = base.GetComponent<AudioSource>();
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00004600 File Offset: 0x00002800
	private void Step()
	{
		this._audio.PlayOneShot(this.footstep);
	}

	// Token: 0x040000A9 RID: 169
	public AudioClip footstep;

	// Token: 0x040000AA RID: 170
	private AudioSource _audio;
}
