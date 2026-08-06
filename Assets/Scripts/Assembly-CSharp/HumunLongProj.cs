using System;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class HumunLongProj : MonoBehaviour
{
	// Token: 0x060000C5 RID: 197 RVA: 0x00006D04 File Offset: 0x00004F04
	public void Start()
	{
		this._mat = base.GetComponent<Renderer>().material;
		UnityEngine.Object.Destroy(base.GetComponent<Collider>(), 0.5f);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x00006D34 File Offset: 0x00004F34
	public void Update()
	{
		if (this.delay > 0f)
		{
			this.delay -= Time.deltaTime;
			return;
		}
		Color color = this._mat.color;
		color.a -= this.speed * Time.deltaTime;
		this._mat.color = color;
		if (color.a <= 0f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00006DB2 File Offset: 0x00004FB2
	public void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("Mob"))
		{
			col.GetComponent<MobHealth>().Damage(this.damage);
		}
	}

	// Token: 0x0400013E RID: 318
	private Material _mat;

	// Token: 0x0400013F RID: 319
	public float speed = 0.1f;

	// Token: 0x04000140 RID: 320
	public float delay = 1f;

	// Token: 0x04000141 RID: 321
	public int damage = 10;
}
