using System;
using UnityEngine;
using UnitySteer;

// Token: 0x020000BE RID: 190
public class SteerToFollowPath : Steering
{
	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00026290 File Offset: 0x00024490
	// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00026298 File Offset: 0x00024498
	public FollowDirection Direction
	{
		get
		{
			return this._direction;
		}
		set
		{
			this._direction = value;
		}
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060004A5 RID: 1189 RVA: 0x000262A1 File Offset: 0x000244A1
	// (set) Token: 0x060004A6 RID: 1190 RVA: 0x000262A9 File Offset: 0x000244A9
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

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000262B2 File Offset: 0x000244B2
	// (set) Token: 0x060004A8 RID: 1192 RVA: 0x000262BA File Offset: 0x000244BA
	public Pathway Path
	{
		get
		{
			return this._path;
		}
		set
		{
			this._path = value;
		}
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x000262C4 File Offset: 0x000244C4
	protected override Vector3 CalculateForce()
	{
		if (this._path == null || this._path.SegmentCount < 2)
		{
			return Vector3.zero;
		}
		float num = (float)this._direction * this._predictionTime * base.Vehicle.Speed;
		Vector3 point = base.Vehicle.PredictFuturePosition(this._predictionTime);
		float num2 = this._path.MapPointToPathDistance(base.Vehicle.Position);
		float num3 = this._path.MapPointToPathDistance(point);
		bool flag = (num <= 0f) ? (num2 > num3) : (num2 < num3);
		PathRelativePosition pathRelativePosition = default(PathRelativePosition);
		this._path.MapPointToPath(point, ref pathRelativePosition);
		if (pathRelativePosition.outside < 0f && flag)
		{
			return Vector3.zero;
		}
		float pathDistance = num2 + num;
		Vector3 target = this._path.MapPathDistanceToPoint(pathDistance);
		return base.Vehicle.GetSeekVector(target);
	}

	// Token: 0x04000495 RID: 1173
	private FollowDirection _direction = FollowDirection.Forward;

	// Token: 0x04000496 RID: 1174
	private float _predictionTime = 2f;

	// Token: 0x04000497 RID: 1175
	private Pathway _path;
}
