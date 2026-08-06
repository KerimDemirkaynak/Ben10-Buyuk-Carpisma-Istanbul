using System;
using UnityEngine;

// Token: 0x0200009D RID: 157
public class SteerForEvasion : Steering
{
	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060003A2 RID: 930 RVA: 0x00023ACF File Offset: 0x00021CCF
	// (set) Token: 0x060003A3 RID: 931 RVA: 0x00023AD7 File Offset: 0x00021CD7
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

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060003A4 RID: 932 RVA: 0x00023AE0 File Offset: 0x00021CE0
	// (set) Token: 0x060003A5 RID: 933 RVA: 0x00023AE8 File Offset: 0x00021CE8
	public Vehicle Menace
	{
		get
		{
			return this._menace;
		}
		set
		{
			this._menace = value;
		}
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00023AF4 File Offset: 0x00021CF4
	protected override Vector3 CalculateForce()
	{
		float magnitude = (this._menace.Position - base.Vehicle.Position).magnitude;
		float num = magnitude / this._menace.Speed;
		float predictionTime = (num <= this._predictionTime) ? num : this._predictionTime;
		Vector3 b = this._menace.PredictFuturePosition(predictionTime);
		Vector3 a = base.Vehicle.Position - b;
		return a - base.Vehicle.Velocity;
	}

	// Token: 0x04000443 RID: 1091
	[SerializeField]
	private Vehicle _menace;

	// Token: 0x04000444 RID: 1092
	[SerializeField]
	private float _predictionTime;
}
