using System;
using UnityEngine;
using UnitySteer;

// Token: 0x020000A5 RID: 165
public class SteerForSphericalObstacleAvoidance : Steering
{
	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060003D8 RID: 984 RVA: 0x0002454B File Offset: 0x0002274B
	// (set) Token: 0x060003D9 RID: 985 RVA: 0x00024553 File Offset: 0x00022753
	public float AvoidanceForceFactor
	{
		get
		{
			return this._avoidanceForceFactor;
		}
		set
		{
			this._avoidanceForceFactor = value;
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060003DA RID: 986 RVA: 0x0002455C File Offset: 0x0002275C
	// (set) Token: 0x060003DB RID: 987 RVA: 0x00024564 File Offset: 0x00022764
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

	// Token: 0x060003DC RID: 988 RVA: 0x00024570 File Offset: 0x00022770
	protected new void Start()
	{
		base.Start();
		base.Vehicle.Radar.ObstacleFactory = new ObstacleFactory(SphericalObstacle.GetObstacle);
	}

	// Token: 0x060003DD RID: 989 RVA: 0x000245A0 File Offset: 0x000227A0
	protected override Vector3 CalculateForce()
	{
		Vector3 vector = Vector3.zero;
		if (base.Vehicle.Radar.Obstacles == null || base.Vehicle.Radar.Obstacles.Count == 0)
		{
			return vector;
		}
		SteerForSphericalObstacleAvoidance.PathIntersection pathIntersection = new SteerForSphericalObstacleAvoidance.PathIntersection(null);
		Vector3 a = base.Vehicle.PredictFuturePosition(this._minTimeToCollision);
		Vector3 line = a - base.Vehicle.Position;
		foreach (Obstacle obstacle in base.Vehicle.Radar.Obstacles)
		{
			SphericalObstacle obs = obstacle as SphericalObstacle;
			SteerForSphericalObstacleAvoidance.PathIntersection pathIntersection2 = this.FindNextIntersectionWithSphere(obs, line);
			if (!pathIntersection.intersect || (pathIntersection2.intersect && pathIntersection2.distance < pathIntersection.distance))
			{
				pathIntersection = pathIntersection2;
			}
		}
		if (pathIntersection.intersect && pathIntersection.distance < line.magnitude)
		{
			Debug.DrawLine(base.Vehicle.Position, pathIntersection.obstacle.center, Color.red);
			Vector3 source = base.Vehicle.Position - pathIntersection.obstacle.center;
			vector = OpenSteerUtility.perpendicularComponent(source, base.transform.forward);
			vector.Normalize();
			vector *= base.Vehicle.MaxForce;
			vector += base.transform.forward * base.Vehicle.MaxForce * this._avoidanceForceFactor;
		}
		return vector;
	}

	// Token: 0x060003DE RID: 990 RVA: 0x0002476C File Offset: 0x0002296C
	public SteerForSphericalObstacleAvoidance.PathIntersection FindNextIntersectionWithSphere(SphericalObstacle obs, Vector3 line)
	{
		Vector3 rhs = base.Vehicle.Position - obs.center;
		SteerForSphericalObstacleAvoidance.PathIntersection result = new SteerForSphericalObstacleAvoidance.PathIntersection(obs);
		obs.annotatePosition();
		Debug.DrawLine(base.Vehicle.Position, base.Vehicle.Position + line, Color.cyan);
		float sqrMagnitude = line.sqrMagnitude;
		float num = 2f * Vector3.Dot(line, rhs);
		float num2 = obs.center.sqrMagnitude;
		num2 += base.Vehicle.Position.sqrMagnitude;
		num2 -= 2f * Vector3.Dot(obs.center, base.Vehicle.Position);
		num2 -= Mathf.Pow(obs.radius + base.Vehicle.ScaledRadius, 2f);
		float num3 = num * num - 4f * sqrMagnitude * num2;
		if (num3 >= 0f)
		{
			result.intersect = true;
			Vector3 dir = Vector3.zero;
			if (num3 == 0f)
			{
				float d = -num / (2f * sqrMagnitude);
				dir = d * line;
			}
			else
			{
				float num4 = (-num + Mathf.Sqrt(num3)) / (2f * sqrMagnitude);
				float num5 = (-num - Mathf.Sqrt(num3)) / (2f * sqrMagnitude);
				if (num4 < 0f && num5 < 0f)
				{
					result.intersect = false;
				}
				else
				{
					dir = ((Mathf.Abs(num4) >= Mathf.Abs(num5)) ? (num5 * line) : (num4 * line));
				}
			}
			Debug.DrawRay(base.Vehicle.Position, dir, Color.red);
			result.distance = dir.magnitude;
		}
		return result;
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00024928 File Offset: 0x00022B28
	private void OnDrawGizmos()
	{
		if (base.Vehicle != null)
		{
			foreach (Obstacle obstacle in base.Vehicle.Radar.Obstacles)
			{
				SphericalObstacle sphericalObstacle = obstacle as SphericalObstacle;
				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(sphericalObstacle.center, sphericalObstacle.radius);
			}
		}
	}

	// Token: 0x04000452 RID: 1106
	[SerializeField]
	private float _avoidanceForceFactor = 0.75f;

	// Token: 0x04000453 RID: 1107
	[SerializeField]
	private float _minTimeToCollision = 2f;

	// Token: 0x020000A6 RID: 166
	public struct PathIntersection
	{
		// Token: 0x060003E0 RID: 992 RVA: 0x000249C4 File Offset: 0x00022BC4
		public PathIntersection(SphericalObstacle obstacle)
		{
			this.obstacle = obstacle;
			this.intersect = false;
			this.distance = float.MaxValue;
		}

		// Token: 0x04000454 RID: 1108
		public bool intersect;

		// Token: 0x04000455 RID: 1109
		public float distance;

		// Token: 0x04000456 RID: 1110
		public SphericalObstacle obstacle;
	}
}
