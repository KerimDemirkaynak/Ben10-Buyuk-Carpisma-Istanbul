using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class EchoCombo3 : MonoBehaviour
{
	// Token: 0x06000074 RID: 116 RVA: 0x0000527C File Offset: 0x0000347C
	public IEnumerator Start()
	{
		for (int i = 0; i < this.amount; i++)
		{
			UnityEngine.Object.Instantiate(this.prefab, base.transform.position + base.transform.forward * (float)i * this.offset, base.transform.rotation);
			yield return new WaitForSeconds(this.interval);
		}
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x040000D4 RID: 212
	public GameObject prefab;

	// Token: 0x040000D5 RID: 213
	public float interval = 0.5f;

	// Token: 0x040000D6 RID: 214
	public int amount = 5;

	// Token: 0x040000D7 RID: 215
	public float offset = 0.5f;
}
