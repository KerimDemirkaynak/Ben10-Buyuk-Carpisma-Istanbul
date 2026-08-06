using System;
using UnityEngine;

// Token: 0x0200004C RID: 76
[RequireComponent(typeof(Rigidbody))]
public class RangedProjectile : MonoBehaviour
{
	// Token: 0x06000136 RID: 310 RVA: 0x00009138 File Offset: 0x00007338
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.maxLife);
		base.transform.position = this.start;
		this._targetPos = this.start;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00009174 File Offset: 0x00007374
	public void OnCollisionEnter(Collision col)
	{
		this.kuyruk.transform.parent = null;
		//this.kuyruk.particleEmitter.emit = false;
		UnityEngine.Object.Instantiate(this.patlama, base.transform.position, base.transform.rotation);
		if (this.patlamaSes != null)
		{
			this.patlama.GetComponent<AudioSource>().PlayOneShot(this.patlamaSes[UnityEngine.Random.Range(0, this.patlamaSes.Length)]);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00009200 File Offset: 0x00007400
	public void OnDrawGizmos()
	{
		if (!base.enabled)
		{
			return;
		}
		float num = this.height;
		Gizmos.color = Color.blue;
		for (float num2 = 0f; num2 < 1f; num2 += 0.05f)
		{
			Gizmos.DrawLine(RangedProjectile.GetPointOnTrail(this.start, this.end, num, num2), RangedProjectile.GetPointOnTrail(this.start, this.end, num, num2 + 0.05f));
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0000927C File Offset: 0x0000747C
	public static Vector3 GetPointOnTrail(Vector3 start, Vector3 end, float height, float t)
	{
		return Vector3.Lerp(start, end, t) + Vector3.up * (-1f * Mathf.Pow(t * 2f - 1f, 2f) + 1f) * height;
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000092CC File Offset: 0x000074CC
	public void FixedUpdate()
	{
		if (Vector3.Distance(base.transform.position, this._targetPos) <= this.reachedDistance)
		{
			this._t += this.resolution;
			this._t = Mathf.Clamp01(this._t);
			this._speedMultiplier = 0.5f + Mathf.Abs(0.5f - this._t);
			this._targetPos = RangedProjectile.GetPointOnTrail(this.start, this.end, this.height, this._t);
		}
		base.GetComponent<Rigidbody>().velocity = (this._targetPos - base.transform.position).normalized * this.speed * this._speedMultiplier;
	}

	// Token: 0x040001D9 RID: 473
	[HideInInspector]
	public Vector3 start;

	// Token: 0x040001DA RID: 474
	[HideInInspector]
	public Vector3 end;

	// Token: 0x040001DB RID: 475
	public float reachedDistance = 0.1f;

	// Token: 0x040001DC RID: 476
	public float speed = 1f;

	// Token: 0x040001DD RID: 477
	public AudioClip[] patlamaSes;

	// Token: 0x040001DE RID: 478
	public GameObject kuyruk;

	// Token: 0x040001DF RID: 479
	public float maxLife = 4f;

	// Token: 0x040001E0 RID: 480
	[HideInInspector]
	public float height = 5f;

	// Token: 0x040001E1 RID: 481
	public float resolution = 0.05f;

	// Token: 0x040001E2 RID: 482
	private Vector3 _targetPos;

	// Token: 0x040001E3 RID: 483
	private float _speedMultiplier;

	// Token: 0x040001E4 RID: 484
	private float _t;

	// Token: 0x040001E5 RID: 485
	public GameObject patlama;
}
