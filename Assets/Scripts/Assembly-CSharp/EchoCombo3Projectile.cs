using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class EchoCombo3Projectile : MonoBehaviour
{
	// Token: 0x0600007C RID: 124 RVA: 0x000053D8 File Offset: 0x000035D8
	public IEnumerator Start()
	{
		iTween.ScaleTo(base.gameObject, new Hashtable
		{
			{
				"scale",
				Vector3.one
			},
			{
				"time",
				this.scaleTime
			},
			{
				"easetype",
				iTween.EaseType.linear
			}
		});
		this._initialColor = base.GetComponent<Renderer>().material.GetColor("_TintColor");
		yield return new WaitForSeconds(this.scaleTime);
		this._fadeOut = true;
		Collider[] cols = Physics.OverlapSphere(base.transform.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
		if (cols != null && cols.Length > 0)
		{
			foreach (Collider col in cols)
			{
				col.GetComponent<MobHealth>().Damage(this.damage);
			}
			UnityEngine.Object.Instantiate(this.hitSparkle, base.transform.position, Quaternion.identity);
		}
		yield return new WaitForSeconds(this.fadeTime);
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000053F4 File Offset: 0x000035F4
	public void Update()
	{
		if (!this._fadeOut)
		{
			return;
		}
		this._initialColor.a = this._initialColor.a - Time.deltaTime * 0.5f;
		base.GetComponent<Renderer>().material.SetColor("_TintColor", this._initialColor);
	}

	// Token: 0x040000DC RID: 220
	public float scaleTime = 2f;

	// Token: 0x040000DD RID: 221
	public float fadeTime = 2f;

	// Token: 0x040000DE RID: 222
	public float radius = 1f;

	// Token: 0x040000DF RID: 223
	public int damage = 20;

	// Token: 0x040000E0 RID: 224
	public GameObject hitSparkle;

	// Token: 0x040000E1 RID: 225
	private bool _fadeOut;

	// Token: 0x040000E2 RID: 226
	private Color _initialColor;
}
