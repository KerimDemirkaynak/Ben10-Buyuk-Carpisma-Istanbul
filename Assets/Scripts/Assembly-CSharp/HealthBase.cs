using System;
using UnityEngine;

// Token: 0x0200002A RID: 42
public abstract class HealthBase : MonoBehaviour
{
	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060000AE RID: 174 RVA: 0x00006574 File Offset: 0x00004774
	// (set) Token: 0x060000AF RID: 175 RVA: 0x0000657C File Offset: 0x0000477C
	public int CurrentHealth { get; protected set; }

	// Token: 0x060000B0 RID: 176
	public abstract void Hit(int amount);

	// Token: 0x060000B1 RID: 177
	public abstract void ReEnable();

	// Token: 0x04000127 RID: 295
	public int maxHealth = 100;
}
