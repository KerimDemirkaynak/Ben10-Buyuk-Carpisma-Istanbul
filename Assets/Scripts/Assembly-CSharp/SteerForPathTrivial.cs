using System;
using UnityEngine;
using UnitySteer;

// Token: 0x02000097 RID: 151
public class SteerForPathTrivial : Steering
{
	// Token: 0x17000036 RID: 54
	// (get) Token: 0x0600037C RID: 892 RVA: 0x00023644 File Offset: 0x00021844
	// (set) Token: 0x0600037D RID: 893 RVA: 0x0002364C File Offset: 0x0002184C
	public Vector3Pathway Path
	{
		get
		{
			return this._path;
		}
		set
		{
			this._path = value;
			this._currentNode = this.FindStartNode();
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x0600037E RID: 894 RVA: 0x00023661 File Offset: 0x00021861
	// (set) Token: 0x0600037F RID: 895 RVA: 0x00023669 File Offset: 0x00021869
	public bool StartsOnFirstSegment
	{
		get
		{
			return this._startsOnFirstSegment;
		}
		set
		{
			this._startsOnFirstSegment = value;
		}
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00023674 File Offset: 0x00021874
	protected override Vector3 CalculateForce()
	{
		Vector3 vector = Vector3.zero;
		if (this._path != null)
		{
			while (vector == Vector3.zero && this._currentNode < this._path.SegmentCount)
			{
				Vector3 target = this._path.Path[this._currentNode];
				vector = base.Vehicle.GetSeekVector(target, false);
				if (vector == Vector3.zero)
				{
					this._currentNode++;
				}
			}
		}
		return vector;
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00023704 File Offset: 0x00021904
	private int FindStartNode()
	{
		int result = -1;
		if (this._startsOnFirstSegment)
		{
			result = 0;
		}
		else
		{
			float num = float.MaxValue;
			Vector3 position = base.Vehicle.Position;
			for (int i = 0; i < this._path.SegmentCount; i++)
			{
				Vector3 a = this._path.Path[i];
				float sqrMagnitude = (a - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = i;
				}
			}
		}
		return result;
	}

	// Token: 0x04000434 RID: 1076
	[SerializeField]
	private bool _startsOnFirstSegment = true;

	// Token: 0x04000435 RID: 1077
	private int _currentNode = -1;

	// Token: 0x04000436 RID: 1078
	private Vector3Pathway _path;
}
