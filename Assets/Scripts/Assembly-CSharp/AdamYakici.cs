using System;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class AdamYakici : MonoBehaviour
{
	// Token: 0x0600000C RID: 12 RVA: 0x00002536 File Offset: 0x00000736
	public void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("Mob"))
		{
			col.GetComponent<MobHealth>().Damage(this.damage);
		}
	}

	// Token: 0x04000016 RID: 22
	public int damage = 100;
}
