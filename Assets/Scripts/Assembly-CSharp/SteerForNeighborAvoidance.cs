using System;
using UnityEngine;
using UnitySteer;

// Token: 0x0200009E RID: 158
public class SteerForNeighborAvoidance : Steering
{
	// Token: 0x17000045 RID: 69
	// (get) Token: 0x060003A8 RID: 936 RVA: 0x00023B9E File Offset: 0x00021D9E
	// (set) Token: 0x060003A9 RID: 937 RVA: 0x00023BAB File Offset: 0x00021DAB
	public float AvoidAngleDegrees
	{
		get
		{
			return OpenSteerUtility.DegreesFromCos(this.AvoidAngleCos);
		}
		set
		{
			this.AvoidAngleCos = OpenSteerUtility.CosFromDegrees(value);
		}
	}

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x060003AA RID: 938 RVA: 0x00023BB9 File Offset: 0x00021DB9
	// (set) Token: 0x060003AB RID: 939 RVA: 0x00023BC1 File Offset: 0x00021DC1
	public float AvoidAngleCos
	{
		get
		{
			return this._avoidAngleCos;
		}
		set
		{
			this._avoidAngleCos = value;
		}
	}

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x060003AC RID: 940 RVA: 0x00023BCA File Offset: 0x00021DCA
	// (set) Token: 0x060003AD RID: 941 RVA: 0x00023BD2 File Offset: 0x00021DD2
	public float MinTimeToCollision
	{
		get
		{
			return this._minTimeToCollision;
		}
		set
		{
			this._minTimeToCollision = value;
		}
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00023BDC File Offset: 0x00021DDC
	protected override Vector3 CalculateForce()
	{
		float num = 0f;
		Vehicle vehicle = null;
		float num2 = this._minTimeToCollision;
		Vector3 vector = Vector3.zero;
		Vector3 position = Vector3.zero;
		foreach (Vehicle vehicle2 in base.Vehicle.Radar.Vehicles)
		{
			if (vehicle2 != this)
			{
				float num3 = base.Vehicle.ScaledRadius + vehicle2.ScaledRadius;
				float num4 = base.Vehicle.PredictNearestApproachTime(vehicle2);
				if (num4 >= 0f && num4 < num2)
				{
					Vector3 zero = Vector3.zero;
					Vector3 zero2 = Vector3.zero;
					float num5 = base.Vehicle.ComputeNearestApproachPositions(vehicle2, num4, ref zero, ref zero2);
					if (num5 < num3)
					{
						num2 = num4;
						vehicle = vehicle2;
						vector = zero2;
						position = zero;
					}
				}
			}
		}
		if (vehicle != null)
		{
			float num6 = Vector3.Dot(base.transform.forward, vehicle.transform.forward);
			if (num6 < -this._avoidAngleCos)
			{
				Vector3 lhs = vector - base.Vehicle.Position;
				float num7 = Vector3.Dot(lhs, base.transform.right);
				num = ((num7 <= 0f) ? 1f : -1f);
			}
			else if (num6 > this._avoidAngleCos)
			{
				Vector3 lhs2 = vehicle.Position - base.Vehicle.Position;
				float num8 = Vector3.Dot(lhs2, base.transform.right);
				num = ((num8 <= 0f) ? 1f : -1f);
			}
			else if (base.Vehicle.Speed < vehicle.Speed || vehicle.Speed == 0f || base.gameObject.GetInstanceID() < vehicle.gameObject.GetInstanceID())
			{
				float num9 = Vector3.Dot(base.transform.right, vehicle.Velocity);
				num = ((num9 <= 0f) ? 1f : -1f);
			}
			num *= base.Vehicle.ScaledRadius + vehicle.ScaledRadius;
			this.AnnotateAvoidNeighbor(vehicle, num, position, vector);
		}
		return base.transform.right * num;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x00023E64 File Offset: 0x00022064
	protected virtual void AnnotateAvoidNeighbor(Vehicle vehicle, float steer, Vector3 position, Vector3 threatPosition)
	{
		Debug.DrawLine(base.Vehicle.Position, vehicle.Position, Color.red);
		Debug.DrawLine(base.Vehicle.Position, position, Color.green);
		Debug.DrawLine(base.Vehicle.Position, threatPosition, Color.magenta);
	}

	// Token: 0x04000445 RID: 1093
	[SerializeField]
	private float _avoidAngleCos = 0.707f;

	// Token: 0x04000446 RID: 1094
	[SerializeField]
	private float _minTimeToCollision = 2f;
}
