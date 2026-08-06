using UnityEngine;

namespace UnitySteer
{
	public abstract class Pathway
	{
		private bool _isCyclic;

		public bool IsCyclic
		{
			get
			{
				return _isCyclic;
			}
			protected set
			{
				_isCyclic = value;
			}
		}

		public float TotalPathLength
		{
			get
			{
				return GetTotalPathLength();
			}
		}

		public Vector3 FirstPoint
		{
			get
			{
				return GetFirstPoint();
			}
		}

		public Vector3 LastPoint
		{
			get
			{
				return GetLastPoint();
			}
		}

		public int SegmentCount
		{
			get
			{
				return GetSegmentCount();
			}
		}

		protected virtual float GetTotalPathLength()
		{
			return 0f;
		}

		protected virtual Vector3 GetFirstPoint()
		{
			return Vector3.zero;
		}

		protected virtual Vector3 GetLastPoint()
		{
			return Vector3.zero;
		}

		protected virtual int GetSegmentCount()
		{
			return 0;
		}

		public virtual Vector3 MapPointToPath(Vector3 point, ref PathRelativePosition tStruct)
		{
			return Vector3.zero;
		}

		public virtual Vector3 MapPathDistanceToPoint(float pathDistance)
		{
			return Vector3.zero;
		}

		public virtual float MapPointToPathDistance(Vector3 point)
		{
			return 0f;
		}

		public bool IsInsidePath(Vector3 point)
		{
			PathRelativePosition tStruct = default(PathRelativePosition);
			MapPointToPath(point, ref tStruct);
			return tStruct.outside < 0f;
		}

		public float HowFarOutsidePath(Vector3 point)
		{
			PathRelativePosition tStruct = default(PathRelativePosition);
			MapPointToPath(point, ref tStruct);
			return tStruct.outside;
		}

		public virtual void DrawGizmos()
		{
		}
	}
}
