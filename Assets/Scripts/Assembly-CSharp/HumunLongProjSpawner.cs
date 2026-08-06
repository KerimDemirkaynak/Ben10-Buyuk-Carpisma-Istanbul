using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class HumunLongProjSpawner : MonoBehaviour
{
	// Token: 0x060000C9 RID: 201 RVA: 0x00006DFC File Offset: 0x00004FFC
	public IEnumerator Start()
	{
		for (int i = 0; i < this.number; i++)
		{
			UnityEngine.Object.Instantiate(this.spawn, base.transform.position + base.transform.forward * this.distance * (float)(i + 1), base.transform.rotation);
			yield return new WaitForSeconds(this.interval);
		}
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x04000142 RID: 322
	public GameObject spawn;

	// Token: 0x04000143 RID: 323
	public int number = 3;

	// Token: 0x04000144 RID: 324
	public float distance = 1f;

	// Token: 0x04000145 RID: 325
	public float interval = 0.5f;
}
