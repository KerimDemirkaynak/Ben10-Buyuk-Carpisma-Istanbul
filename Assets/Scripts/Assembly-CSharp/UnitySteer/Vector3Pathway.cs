using C5;
using UnityEngine;

namespace UnitySteer
{
	public class Vector3Pathway : Pathway
	{
		private IList<Vector3> _path;

		private float _totalPathLength;

		private IList<float> _lengths;

		private IList<Vector3> _normals;

		private IList<Vector3> _points;

		private float _radius = 0.5f;

		public IList<Vector3> Path
		{
			get
			{
				return _path;
			}
		}

		public Vector3Pathway()
		{
			_points = new ArrayList<Vector3>(10);
			_lengths = new ArrayList<float>(10);
			_normals = new ArrayList<Vector3>(10);
		}

		public Vector3Pathway(IList<Vector3> path, float radius, bool cyclic)
		{
			Initialize(path, radius, cyclic);
		}

		protected override Vector3 GetFirstPoint()
		{
			return _points.First;
		}

		protected override Vector3 GetLastPoint()
		{
			return _points.Last;
		}

		protected override float GetTotalPathLength()
		{
			return _totalPathLength;
		}

		protected override int GetSegmentCount()
		{
			return _points.Count;
		}

		public void Initialize(IList<Vector3> path, float radius, bool cyclic)
		{
			_path = path;
			_radius = radius;
			base.IsCyclic = false;
			int num = path.Count;
			_totalPathLength = 0f;
			if (cyclic)
			{
				num++;
			}
			_points = new ArrayList<Vector3>(num);
			_lengths = new ArrayList<float>(num);
			_normals = new ArrayList<Vector3>(num);
			for (int i = 0; i < num; i++)
			{
				AddPoint(path[i]);
			}
		}

		public void AddPoint(Vector3 point)
		{
			if (_points.Count > 0)
			{
				Vector3 vector = point - _points.Last;
				float magnitude = vector.magnitude;
				_lengths.Add(magnitude);
				_normals.Add(vector / magnitude);
				_totalPathLength += magnitude;
			}
			else
			{
				_normals.Add(Vector3.zero);
				_lengths.Add(0f);
			}
			_points.Add(point);
		}

		public override Vector3 MapPointToPath(Vector3 point, ref PathRelativePosition pathRelative)
		{
			float num = float.MaxValue;
			Vector3 vector = Vector3.zero;
			pathRelative.segmentIndex = -1;
			for (int i = 1; i < _points.Count; i++)
			{
				float segmentLength = _lengths[i];
				Vector3 vector2 = _normals[i];
				Vector3 chosenPoint = Vector3.zero;
				float num2 = OpenSteerUtility.PointToSegmentDistance(point, _points[i - 1], _points[i], vector2, segmentLength, ref chosenPoint);
				if (num2 < num)
				{
					num = num2;
					vector = chosenPoint;
					pathRelative.tangent = vector2;
					pathRelative.segmentIndex = i;
				}
			}
			pathRelative.outside = (vector - point).magnitude - _radius;
			return vector;
		}

		public override float MapPointToPathDistance(Vector3 point)
		{
			if (_points.Count < 2)
			{
				return 0f;
			}
			float num = float.MaxValue;
			float num2 = 0f;
			float result = 0f;
			for (int i = 1; i < _points.Count; i++)
			{
				float segmentProjection = 0f;
				float num3 = _lengths[i];
				Vector3 segmentNormal = _normals[i];
				float num4 = OpenSteerUtility.PointToSegmentDistance(point, _points[i - 1], _points[i], segmentNormal, num3, ref segmentProjection);
				if (num4 < num)
				{
					num = num4;
					result = num2 + segmentProjection;
				}
				num2 += num3;
			}
			return result;
		}

		public override Vector3 MapPathDistanceToPoint(float pathDistance)
		{
			float num = pathDistance;
			if (base.IsCyclic)
			{
				num = pathDistance - _totalPathLength * Mathf.Floor(pathDistance / _totalPathLength);
			}
			else
			{
				if (pathDistance < 0f)
				{
					return _points.First;
				}
				if (pathDistance >= _totalPathLength)
				{
					return _points.Last;
				}
			}
			Vector3 result = Vector3.zero;
			for (int i = 1; i < _points.Count; i++)
			{
				float num2 = _lengths[i];
				if (num2 < num)
				{
					num -= num2;
					continue;
				}
				float t = num / num2;
				result = Vector3.Lerp(_points[i - 1], _points[i], t);
				break;
			}
			return result;
		}

		public override void DrawGizmos()
		{
			for (int i = 0; i < _points.Count - 1; i++)
			{
				Debug.DrawLine(_points[i], _points[i + 1], Color.green);
			}
		}
	}
}
