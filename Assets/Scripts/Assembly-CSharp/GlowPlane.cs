using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class GlowPlane : MonoBehaviour
{
	// Token: 0x0600009C RID: 156 RVA: 0x00005FEC File Offset: 0x000041EC
	private void Start()
	{
		if (!this._playerTransform)
		{
			this._playerTransform = GameObject.Find("Player").transform;
		}
		this._pos = base.transform.position;
		this._scale = base.transform.localScale;
		this._mat = base.GetComponent<Renderer>().material;
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00006054 File Offset: 0x00004254
	private void Update()
	{
		Vector3 vector = this._pos - this._playerTransform.position;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		base.transform.localScale = Vector3.Lerp(Vector3.one * this.minGlow, this._scale, Mathf.Clamp01(magnitude * 0.35f));
		this._mat.SetColor("_TintColor", this.glowColor * Mathf.Clamp(magnitude * 0.1f, this.minGlow, this.maxGlow));
		this._lastBlink += Time.deltaTime;
		if (this._lastBlink >= this.blinkInterval)
		{
			base.GetComponent<Renderer>().enabled = !base.GetComponent<Renderer>().enabled;
			this._lastBlink = 0f;
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00006138 File Offset: 0x00004338
	private void OnDrawGizmos()
	{
		Color color = this.glowColor;
		color.a = this.maxGlow * 0.25f;
		Gizmos.color = color;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Vector3 size = 5f * Vector3.Scale(Vector3.one, new Vector3(1f, 0f, 1f));
		Gizmos.DrawCube(Vector3.zero, size);
		Gizmos.matrix = Matrix4x4.identity;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x000061B4 File Offset: 0x000043B4
	private void OnDrawGizmosSelected()
	{
		Color color = this.glowColor;
		color.a = this.maxGlow;
		Gizmos.color = color;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Vector3 size = 5f * Vector3.Scale(Vector3.one, new Vector3(1f, 0f, 1f));
		Gizmos.DrawCube(Vector3.zero, size);
		Gizmos.matrix = Matrix4x4.identity;
	}

	// Token: 0x0400010D RID: 269
	public Color glowColor = Color.white;

	// Token: 0x0400010E RID: 270
	private Transform _playerTransform;

	// Token: 0x0400010F RID: 271
	private Vector3 _pos;

	// Token: 0x04000110 RID: 272
	private Vector3 _scale;

	// Token: 0x04000111 RID: 273
	private Material _mat;

	// Token: 0x04000112 RID: 274
	public float maxGlow = 0.5f;

	// Token: 0x04000113 RID: 275
	public float minGlow = 0.2f;

	// Token: 0x04000114 RID: 276
	public float blinkInterval = 0.4f;

	// Token: 0x04000115 RID: 277
	private float _lastBlink;
}
