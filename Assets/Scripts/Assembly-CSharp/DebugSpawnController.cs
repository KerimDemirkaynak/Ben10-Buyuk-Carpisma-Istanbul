using System;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class DebugSpawnController : MonoBehaviour
{
	// Token: 0x0600004E RID: 78 RVA: 0x0000423C File Offset: 0x0000243C
	private void Update()
	{
		if (!Input.GetKeyUp(KeyCode.F))
		{
			return;
		}
		SingleMobSpawner[] array = UnityEngine.Object.FindObjectsOfType(typeof(SingleMobSpawner)) as SingleMobSpawner[];
		if (array != null)
		{
			foreach (SingleMobSpawner singleMobSpawner in array)
			{
				singleMobSpawner.DoSpawn();
			}
		}
	}
}
