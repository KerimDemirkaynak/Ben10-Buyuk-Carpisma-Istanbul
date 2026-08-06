using System;
using UnityEngine;
using UnitySteer;

// Token: 0x020000A2 RID: 162
public class SteerForPursuit : Steering
{
	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060003CC RID: 972 RVA: 0x0002421A File Offset: 0x0002241A
	// (set) Token: 0x060003CD RID: 973 RVA: 0x00024222 File Offset: 0x00022422
	public float MaxPredictionTime
	{
		get
		{
			return this._maxPredictionTime;
		}
		set
		{
			this._maxPredictionTime = value;
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060003CE RID: 974 RVA: 0x0002422B File Offset: 0x0002242B
	// (set) Token: 0x060003CF RID: 975 RVA: 0x00024233 File Offset: 0x00022433
	public DetectableObject Quarry
	{
		get
		{
			return this._quarry;
		}
		set
		{
			if (this._quarry != value)
			{
				base.ReportedArrival = false;
				this._quarry = value;
			}
		}
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00024254 File Offset: 0x00022454
	protected override Vector3 CalculateForce()
	{
		if (this._quarry == null)
		{
			base.enabled = false;
			return Vector3.zero;
		}
		Vector3 vector = Vector3.zero;
		Vector3 a = this._quarry.Position - base.Vehicle.Position;
		float magnitude = a.magnitude;
		float num = base.Vehicle.ScaledRadius + this._quarry.ScaledRadius;
		if (magnitude > num)
		{
			Vector3 rhs = a / magnitude;
			float x = Vector3.Dot(base.transform.forward, this._quarry.transform.forward);
			float x2 = Vector3.Dot(base.transform.forward, rhs);
			float num2 = magnitude / base.Vehicle.Speed;
			int num3 = OpenSteerUtility.intervalComparison(x2, -0.707f, 0.707f);
			int num4 = OpenSteerUtility.intervalComparison(x, -0.707f, 0.707f);
			float num5 = 0f;
			int num6 = num3;
			switch (num6 + 1)
			{
			case 0:
			{
				int num7 = num4;
				switch (num7 + 1)
				{
				case 0:
					num5 = 2f;
					break;
				case 1:
					num5 = 2f;
					break;
				case 2:
					num5 = 0.5f;
					break;
				}
				break;
			}
			case 1:
			{
				int num7 = num4;
				switch (num7 + 1)
				{
				case 0:
					num5 = 4f;
					break;
				case 1:
					num5 = 0.8f;
					break;
				case 2:
					num5 = 1f;
					break;
				}
				break;
			}
			case 2:
			{
				int num7 = num4;
				switch (num7 + 1)
				{
				case 0:
					num5 = 0.85f;
					break;
				case 1:
					num5 = 1.8f;
					break;
				case 2:
					num5 = 4f;
					break;
				}
				break;
			}
			}
			float num8 = num2 * num5;
			float predictionTime = (num8 <= this._maxPredictionTime) ? num8 : this._maxPredictionTime;
			Vector3 vector2 = this._quarry.PredictFuturePosition(predictionTime);
			vector = base.Vehicle.GetSeekVector(vector2);
			Debug.DrawLine(base.Vehicle.Position, vector, Color.blue);
			Debug.DrawLine(this.Quarry.Position, vector2, Color.cyan);
			Debug.DrawRay(vector2, Vector3.up * 4f, Color.cyan);
		}
		return vector;
	}

	// Token: 0x0400044F RID: 1103
	[SerializeField]
	private DetectableObject _quarry;

	// Token: 0x04000450 RID: 1104
	[SerializeField]
	private float _maxPredictionTime = 5f;
}
