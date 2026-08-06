using System;
using UnityEngine;
using UnitySteer;

// Token: 0x02000096 RID: 150
public class SteerForPathPredictiveTrivial : Steering
{
	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000376 RID: 886 RVA: 0x00023587 File Offset: 0x00021787
	// (set) Token: 0x06000377 RID: 887 RVA: 0x0002358F File Offset: 0x0002178F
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

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000378 RID: 888 RVA: 0x00023598 File Offset: 0x00021798
	// (set) Token: 0x06000379 RID: 889 RVA: 0x000235A0 File Offset: 0x000217A0
	public Vector3Pathway Path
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

	// Token: 0x0600037A RID: 890 RVA: 0x000235AC File Offset: 0x000217AC
	protected override Vector3 CalculateForce()
	{
		Vector3 result = Vector3.zero;
		if (this._path != null)
		{
			PathRelativePosition pathRelativePosition = default(PathRelativePosition);
			Vector3 vector = base.Vehicle.PredictFuturePosition(this._predictionTime);
			Vector3 vector2 = this._path.MapPointToPath(vector, ref pathRelativePosition);
			Debug.DrawLine(base.Vehicle.Position, vector, Color.red);
			Debug.DrawLine(base.Vehicle.Position, vector2, Color.green);
			result = base.Vehicle.GetSeekVector(vector2, false);
		}
		return result;
	}

	// Token: 0x04000432 RID: 1074
	[SerializeField]
	private float _predictionTime = 1f;

	// Token: 0x04000433 RID: 1075
	private Vector3Pathway _path;
}
