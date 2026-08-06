using System;
using UnityEngine;

// Token: 0x0200000C RID: 12
public class BossFlameDamager : MonoBehaviour
{
	// Token: 0x06000026 RID: 38 RVA: 0x00003642 File Offset: 0x00001842
	public void Start()
	{
		this._transform = base.transform;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00003650 File Offset: 0x00001850
	public void Update()
	{
		this._lastDamage += Time.deltaTime;
		if (this._lastDamage < this.interval)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(this._transform.position + this._transform.forward * this.forwardOffset, this.radius, 1 << LayerMask.NameToLayer("Player"));
		if (array != null && array.Length > 0)
		{
			array[0].gameObject.GetComponent<HealthBase>().Hit(this.damagePerInterval);
		}
		this._lastDamage = 0f;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x000036F4 File Offset: 0x000018F4
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position + base.transform.forward * this.forwardOffset, this.radius);
	}

	// Token: 0x0400005D RID: 93
	public float radius = 1f;

	// Token: 0x0400005E RID: 94
	public float forwardOffset;

	// Token: 0x0400005F RID: 95
	public int damagePerInterval = 1;

	// Token: 0x04000060 RID: 96
	public float interval = 1f;

	// Token: 0x04000061 RID: 97
	private float _lastDamage;

	// Token: 0x04000062 RID: 98
	private Transform _transform;
}
