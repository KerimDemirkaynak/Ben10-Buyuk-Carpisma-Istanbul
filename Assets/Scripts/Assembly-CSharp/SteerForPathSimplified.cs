using System;
using UnityEngine;
using UnitySteer;

// Token: 0x020000A0 RID: 160
public class SteerForPathSimplified : Steering
{
	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060003BE RID: 958 RVA: 0x00024050 File Offset: 0x00022250
	// (set) Token: 0x060003BF RID: 959 RVA: 0x00024058 File Offset: 0x00022258
	public float PredictionTime
	{
		get
		{
			return this._predictionTime;
		}
		set
		{
			this._predictionTime = value;
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060003C0 RID: 960 RVA: 0x00024061 File Offset: 0x00022261
	// (set) Token: 0x060003C1 RID: 961 RVA: 0x00024069 File Offset: 0x00022269
	public float MinSpeedToConsider
	{
		get
		{
			return this._minSpeedToConsider;
		}
		set
		{
			this._minSpeedToConsider = value;
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060003C2 RID: 962 RVA: 0x00024072 File Offset: 0x00022272
	// (set) Token: 0x060003C3 RID: 963 RVA: 0x0002407A File Offset: 0x0002227A
	public Pathway Path { get; set; }

	// Token: 0x060003C4 RID: 964 RVA: 0x00024084 File Offset: 0x00022284
	protected override Vector3 CalculateForce()
	{
		if (this.Path == null || this.Path.SegmentCount < 2)
		{
			return Vector3.zero;
		}
		float num = (base.Vehicle.Speed <= this._minSpeedToConsider) ? (this._minSpeedToConsider + this._predictionTime) : base.Vehicle.Speed;
		float num2 = this._predictionTime * num;
		float num3 = this.Path.MapPointToPathDistance(base.Vehicle.Position);
		float num4 = num3 + num2;
		Vector3 target = this.Path.MapPathDistanceToPoint(num4);
		Vector3 seekVector = base.Vehicle.GetSeekVector(target, false);
		if (seekVector == Vector3.zero && num4 <= this.Path.TotalPathLength)
		{
			target = this.Path.MapPathDistanceToPoint(num4 + 1.5f * base.Vehicle.ArrivalRadius);
			seekVector = base.Vehicle.GetSeekVector(target, false);
		}
		return seekVector;
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x0002417D File Offset: 0x0002237D
	protected void OnDrawGizmosSelected()
	{
		if (this.Path != null)
		{
			this.Path.DrawGizmos();
		}
	}

	// Token: 0x0400044B RID: 1099
	[SerializeField]
	private float _predictionTime = 1.5f;

	// Token: 0x0400044C RID: 1100
	[SerializeField]
	private float _minSpeedToConsider = 0.25f;
}
