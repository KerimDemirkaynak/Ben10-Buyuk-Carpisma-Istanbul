using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class MobDriver : MonoBehaviour
{
	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000770D File Offset: 0x0000590D
	// (set) Token: 0x060000F1 RID: 241 RVA: 0x00007718 File Offset: 0x00005918
	public MobState State
	{
		get
		{
			return this._state;
		}
		protected set
		{
			if (this._state == value)
			{
				return;
			}
			this._state = value;
			if (this.onStateChanged != null)
			{
				this.onStateChanged(this._state);
			}
		}
	}

	// Token: 0x04000168 RID: 360
	public MobDriver.OnStateChangedFunc onStateChanged;

	// Token: 0x04000169 RID: 361
	private MobState _state;

	// Token: 0x02000039 RID: 57
	// (Invoke) Token: 0x060000F3 RID: 243
	public delegate void OnStateChangedFunc(MobState state);
}
