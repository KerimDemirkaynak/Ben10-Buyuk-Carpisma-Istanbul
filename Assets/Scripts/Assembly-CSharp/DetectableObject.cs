using System;
using UnityEngine;

// Token: 0x02000095 RID: 149
public class DetectableObject : MonoBehaviour
{
	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000369 RID: 873 RVA: 0x000233F1 File Offset: 0x000215F1
	public Vector3 Position
	{
		get
		{
			if (this._transform == null)
			{
				this._transform = base.GetComponent<Transform>();
			}
			return this._transform.position + this._scaledCenter;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x0600036A RID: 874 RVA: 0x00023426 File Offset: 0x00021626
	// (set) Token: 0x0600036B RID: 875 RVA: 0x0002342E File Offset: 0x0002162E
	public Vector3 Center
	{
		get
		{
			return this._center;
		}
		set
		{
			this._center = value;
			this.RecalculateScaledValues();
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600036C RID: 876 RVA: 0x0002343D File Offset: 0x0002163D
	// (set) Token: 0x0600036D RID: 877 RVA: 0x00023445 File Offset: 0x00021645
	public float Radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = Mathf.Clamp(value, 0.01f, float.MaxValue);
			this.RecalculateScaledValues();
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600036E RID: 878 RVA: 0x00023463 File Offset: 0x00021663
	public Vector3 ScaledCenter
	{
		get
		{
			return this._scaledCenter;
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600036F RID: 879 RVA: 0x0002346B File Offset: 0x0002166B
	public float ScaledRadius
	{
		get
		{
			return this._scaledRadius;
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000370 RID: 880 RVA: 0x00023473 File Offset: 0x00021673
	public float SquaredRadius
	{
		get
		{
			return this._squaredRadius;
		}
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0002347B File Offset: 0x0002167B
	protected virtual void Awake()
	{
		this._transform = base.GetComponent<Transform>();
		this.RecalculateScaledValues();
	}

	// Token: 0x06000372 RID: 882 RVA: 0x0002348F File Offset: 0x0002168F
	public virtual Vector3 PredictFuturePosition(float predictionTime)
	{
		return this._transform.position;
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0002349C File Offset: 0x0002169C
	protected virtual void RecalculateScaledValues()
	{
		if (this._transform == null)
		{
			this._transform = base.GetComponent<Transform>();
		}
		Vector3 lossyScale = this._transform.lossyScale;
		this._scaledRadius = this._radius * Mathf.Max(lossyScale.x, Mathf.Max(lossyScale.y, lossyScale.z));
		this._scaledCenter = Vector3.Scale(this._center, lossyScale);
		this._squaredRadius = this._scaledRadius * this._scaledRadius;
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00023524 File Offset: 0x00021724
	protected virtual void OnDrawGizmos()
	{
		if (this._drawGizmos)
		{
			if (this._transform == null)
			{
				this._transform = base.GetComponent<Transform>();
			}
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(this.Position, this.ScaledRadius);
		}
	}

	// Token: 0x0400042B RID: 1067
	private float _squaredRadius;

	// Token: 0x0400042C RID: 1068
	protected Transform _transform;

	// Token: 0x0400042D RID: 1069
	[SerializeField]
	protected bool _drawGizmos;

	// Token: 0x0400042E RID: 1070
	[HideInInspector]
	[SerializeField]
	private Vector3 _center;

	// Token: 0x0400042F RID: 1071
	[HideInInspector]
	[SerializeField]
	private Vector3 _scaledCenter;

	// Token: 0x04000430 RID: 1072
	[SerializeField]
	[HideInInspector]
	private float _scaledRadius = 1f;

	// Token: 0x04000431 RID: 1073
	[HideInInspector]
	[SerializeField]
	private float _radius = 1f;
}
