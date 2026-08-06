using System;
using UnityEngine;
using UnitySteer;

// Token: 0x020000A9 RID: 169
public class SteerForWander : Steering
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060003EA RID: 1002 RVA: 0x00024AD3 File Offset: 0x00022CD3
	// (set) Token: 0x060003EB RID: 1003 RVA: 0x00024ADB File Offset: 0x00022CDB
	public float MaxLatitudeSide
	{
		get
		{
			return this._maxLatitudeSide;
		}
		set
		{
			this._maxLatitudeSide = value;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060003EC RID: 1004 RVA: 0x00024AE4 File Offset: 0x00022CE4
	// (set) Token: 0x060003ED RID: 1005 RVA: 0x00024AEC File Offset: 0x00022CEC
	public float MaxLatitudeUp
	{
		get
		{
			return this._maxLatitudeUp;
		}
		set
		{
			this._maxLatitudeUp = value;
		}
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00024AF8 File Offset: 0x00022CF8
	protected override Vector3 CalculateForce()
	{
		float maxSpeed = base.Vehicle.MaxSpeed;
		this._wanderSide = OpenSteerUtility.scalarRandomWalk(this._wanderSide, maxSpeed, -this._maxLatitudeSide, this._maxLatitudeSide);
		this._wanderUp = OpenSteerUtility.scalarRandomWalk(this._wanderUp, maxSpeed, -this._maxLatitudeUp, this._maxLatitudeUp);
		return base.transform.right * this._wanderSide + base.transform.up * this._wanderUp;
	}

	// Token: 0x0400045A RID: 1114
	private float _wanderSide;

	// Token: 0x0400045B RID: 1115
	private float _wanderUp;

	// Token: 0x0400045C RID: 1116
	[SerializeField]
	private float _maxLatitudeSide = 2f;

	// Token: 0x0400045D RID: 1117
	[SerializeField]
	private float _maxLatitudeUp = 2f;
}
