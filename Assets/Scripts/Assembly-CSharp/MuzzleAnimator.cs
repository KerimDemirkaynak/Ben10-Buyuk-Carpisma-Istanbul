using System;
using UnityEngine;

// Token: 0x0200003D RID: 61
public class MuzzleAnimator : MonoBehaviour
{
	// Token: 0x060000FE RID: 254 RVA: 0x00007A78 File Offset: 0x00005C78
	private void Update()
	{
		this._lastChange += Time.deltaTime;
		if (this._lastChange < this.interval)
		{
			return;
		}
		base.GetComponent<Renderer>().material.mainTexture = this.textures[UnityEngine.Random.Range(0, this.textures.Length)];
		this._lastChange = 0f;
	}

	// Token: 0x0400017A RID: 378
	public Texture2D[] textures;

	// Token: 0x0400017B RID: 379
	public float interval = 0.1f;

	// Token: 0x0400017C RID: 380
	private float _lastChange;
}
