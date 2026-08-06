using System;
using UnityEngine;
using UnitySteer;

// Token: 0x0200009F RID: 159
public abstract class SteerForNeighbors : Steering
{
	// Token: 0x17000048 RID: 72
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x00023EE2 File Offset: 0x000220E2
	// (set) Token: 0x060003B2 RID: 946 RVA: 0x00023EEA File Offset: 0x000220EA
	public float AngleCos
	{
		get
		{
			return this._angleCos;
		}
		set
		{
			this._angleCos = Mathf.Clamp(value, -1f, 1f);
		}
	}

	// Token: 0x17000049 RID: 73
	// (get) Token: 0x060003B3 RID: 947 RVA: 0x00023F02 File Offset: 0x00022102
	// (set) Token: 0x060003B4 RID: 948 RVA: 0x00023F0F File Offset: 0x0002210F
	public float AngleDegrees
	{
		get
		{
			return OpenSteerUtility.DegreesFromCos(this._angleCos);
		}
		set
		{
			this._angleCos = OpenSteerUtility.CosFromDegrees(value);
		}
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060003B5 RID: 949 RVA: 0x00023F1D File Offset: 0x0002211D
	// (set) Token: 0x060003B6 RID: 950 RVA: 0x00023F25 File Offset: 0x00022125
	public LayerMask LayersChecked
	{
		get
		{
			return this._layersChecked;
		}
		set
		{
			this._layersChecked = value;
		}
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060003B7 RID: 951 RVA: 0x00023F2E File Offset: 0x0002212E
	// (set) Token: 0x060003B8 RID: 952 RVA: 0x00023F36 File Offset: 0x00022136
	public float MinRadius
	{
		get
		{
			return this._minRadius;
		}
		set
		{
			this._minRadius = value;
		}
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060003B9 RID: 953 RVA: 0x00023F3F File Offset: 0x0002213F
	// (set) Token: 0x060003BA RID: 954 RVA: 0x00023F47 File Offset: 0x00022147
	public float MaxRadius
	{
		get
		{
			return this._maxRadius;
		}
		set
		{
			this._maxRadius = value;
		}
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00023F50 File Offset: 0x00022150
	protected override Vector3 CalculateForce()
	{
		Vector3 vector = Vector3.zero;
		int num = 0;
		for (int i = 0; i < base.Vehicle.Radar.Vehicles.Count; i++)
		{
			Vehicle vehicle = base.Vehicle.Radar.Vehicles[i];
			if ((1 << vehicle.gameObject.layer & this.LayersChecked) != 0 && base.Vehicle.IsInNeighborhood(vehicle, this.MinRadius, this.MaxRadius, this.AngleCos))
			{
				Debug.DrawLine(base.Vehicle.Position, vehicle.Position, Color.magenta);
				vector += this.CalculateNeighborContribution(vehicle);
				num++;
			}
		}
		if (num > 0)
		{
			vector /= (float)num;
			vector.Normalize();
		}
		return vector;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x0002402B File Offset: 0x0002222B
	protected virtual Vector3 CalculateNeighborContribution(Vehicle other)
	{
		return Vector3.zero;
	}

	// Token: 0x04000447 RID: 1095
	[SerializeField]
	private float _minRadius = 3f;

	// Token: 0x04000448 RID: 1096
	[SerializeField]
	private float _maxRadius = 7.5f;

	// Token: 0x04000449 RID: 1097
	[SerializeField]
	private float _angleCos = 0.7f;

	// Token: 0x0400044A RID: 1098
	[SerializeField]
	private LayerMask _layersChecked;
}
