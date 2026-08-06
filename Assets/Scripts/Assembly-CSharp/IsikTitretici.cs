using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class IsikTitretici : MonoBehaviour
{
	// Token: 0x060000DC RID: 220 RVA: 0x00007318 File Offset: 0x00005518
	private IEnumerator Start()
	{
		while (base.enabled)
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(this.min, this.max));
			base.GetComponent<Light>().enabled = !base.GetComponent<Light>().enabled;
		}
		yield break;
	}

	// Token: 0x0400015B RID: 347
	public float min = 0.1f;

	// Token: 0x0400015C RID: 348
	public float max = 2f;
}
