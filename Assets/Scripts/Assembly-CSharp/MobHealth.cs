using System;
using UnityEngine;

// Token: 0x0200003A RID: 58
public abstract class MobHealth : MonoBehaviour
{
	// Token: 0x060000F7 RID: 247 RVA: 0x00007764 File Offset: 0x00005964
	public void Damage(int amount)
	{
		this.hitPoints -= amount;
		if (this.hitPoints <= 0)
		{
			this.Die();
		}
		this.OnHit();
	}

	// Token: 0x060000F8 RID: 248
	public abstract void Die();

	// Token: 0x060000F9 RID: 249
	public abstract void OnHit();

	// Token: 0x0400016A RID: 362
	public int hitPoints = 1;
}
