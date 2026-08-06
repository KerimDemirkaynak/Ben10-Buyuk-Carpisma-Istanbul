using System;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class PlayerSounds : MonoBehaviour
{
	// Token: 0x06000125 RID: 293 RVA: 0x00008A22 File Offset: 0x00006C22
	private void Start()
	{
		this._source = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00008A30 File Offset: 0x00006C30
	private void SesCal(int i)
	{
		if (this.sesler != null && this.sesler.Length > i)
		{
			this._source.PlayOneShot(this.sesler[i]);
		}
	}

	// Token: 0x040001C0 RID: 448
	public AudioClip[] sesler;

	// Token: 0x040001C1 RID: 449
	private AudioSource _source;
}
