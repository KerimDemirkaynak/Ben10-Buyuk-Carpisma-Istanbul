using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class IsikKarartici : MonoBehaviour
{
	// Token: 0x060000D9 RID: 217 RVA: 0x00007269 File Offset: 0x00005469
	private void Start()
	{
		this._light = base.GetComponent<Light>();
		this._initialIntensity = this._light.intensity;
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00007288 File Offset: 0x00005488
	private void Update()
	{
		if (!this.shouldDie)
		{
			return;
		}
		this._fadeTime += Time.deltaTime;
		this._light.intensity = Mathf.Lerp(this._initialIntensity, 0f, this._fadeTime / this.fadeTime);
		if (this._fadeTime >= this.fadeTime)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000156 RID: 342
	public bool shouldDie;

	// Token: 0x04000157 RID: 343
	public float fadeTime = 1f;

	// Token: 0x04000158 RID: 344
	private Light _light;

	// Token: 0x04000159 RID: 345
	private float _initialIntensity;

	// Token: 0x0400015A RID: 346
	private float _fadeTime;
}
