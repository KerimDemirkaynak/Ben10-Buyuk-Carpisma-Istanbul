using System;
using C5;
using UnityEngine;

// Token: 0x02000099 RID: 153
public class RadarPing : Radar
{
	// Token: 0x17000042 RID: 66
	// (get) Token: 0x06000397 RID: 919 RVA: 0x000239C7 File Offset: 0x00021BC7
	// (set) Token: 0x06000398 RID: 920 RVA: 0x000239CF File Offset: 0x00021BCF
	public float DetectionRadius
	{
		get
		{
			return this._detectionRadius;
		}
		set
		{
			this._detectionRadius = value;
		}
	}

	// Token: 0x06000399 RID: 921 RVA: 0x000239D8 File Offset: 0x00021BD8
	private void OnDrawGizmos()
	{
		if (this._drawGizmos)
		{
			Vector3 center = (!(base.Vehicle == null)) ? base.Vehicle.Position : base.transform.position;
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireSphere(center, this._detectionRadius);
		}
	}

	// Token: 0x0600039A RID: 922 RVA: 0x00023A34 File Offset: 0x00021C34
	protected override IList<Collider> Detect()
	{
		Collider[] items = Physics.OverlapSphere(base.Vehicle.Position, this._detectionRadius, base.LayersChecked);
		ArrayList<Collider> arrayList = new ArrayList<Collider>();
		arrayList.AddAll<Collider>(items);
		return arrayList;
	}

	// Token: 0x04000441 RID: 1089
	[SerializeField]
	private float _detectionRadius = 10f;

	// Token: 0x04000442 RID: 1090
	[SerializeField]
	private bool _drawGizmos;
}
