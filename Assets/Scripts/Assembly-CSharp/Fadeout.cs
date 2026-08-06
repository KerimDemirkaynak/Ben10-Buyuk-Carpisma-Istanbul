using System;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class Fadeout : MonoBehaviour
{
	// Token: 0x06000090 RID: 144 RVA: 0x000059FD File Offset: 0x00003BFD
	public void Start()
	{
		this._mat = base.GetComponent<Renderer>().material;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00005A10 File Offset: 0x00003C10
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

	// Token: 0x040000F8 RID: 248
	private Material _mat;

	// Token: 0x040000F9 RID: 249
	public float speed = 0.1f;

	// Token: 0x040000FA RID: 250
	public float delay = 1f;
}
