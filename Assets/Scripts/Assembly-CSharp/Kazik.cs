using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class Kazik : MonoBehaviour
{
	// Token: 0x060000E8 RID: 232 RVA: 0x0000752D File Offset: 0x0000572D
	private void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, 2f * this.lifetime);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00007548 File Offset: 0x00005748
	private void Update()
	{
		if (this.lifetime < 0f)
		{
			base.transform.Translate(0f, -1f * Time.deltaTime, 0f, Space.World);
		}
		else
		{
			this.lifetime -= Time.deltaTime;
		}
	}

	// Token: 0x060000EA RID: 234 RVA: 0x000075A0 File Offset: 0x000057A0
	private void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("Mob"))
		{
			MobHealth component = col.GetComponent<MobHealth>();
			if (component != null)
			{
				component.Damage(this.damage);
			}
		}
	}

	// Token: 0x04000164 RID: 356
	public float lifetime = 3f;

	// Token: 0x04000165 RID: 357
	public int damage = 20;
}
