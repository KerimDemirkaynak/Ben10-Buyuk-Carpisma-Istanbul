using System;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class SingleMobSpawner : MonoBehaviour
{
	// Token: 0x0600016D RID: 365 RVA: 0x0000A936 File Offset: 0x00008B36
	private void Update()
	{
		if (Input.GetKeyUp(this.spawnKey))
		{
			this.DoSpawn();
		}
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000A950 File Offset: 0x00008B50
	public void DoSpawn()
	{
		UnityEngine.Object.Instantiate(this.spawn, base.transform.position, Quaternion.identity);
	}

	// Token: 0x04000231 RID: 561
	public GameObject spawn;

	// Token: 0x04000232 RID: 562
	public KeyCode spawnKey;
}
