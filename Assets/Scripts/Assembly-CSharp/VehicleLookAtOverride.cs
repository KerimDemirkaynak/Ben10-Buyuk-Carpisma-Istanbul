using System;
using UnityEngine;
using UnitySteer;

// Token: 0x020000AC RID: 172
[RequireComponent(typeof(AutonomousVehicle))]
public class VehicleLookAtOverride : MonoBehaviour
{
	// Token: 0x1700006F RID: 111
	// (get) Token: 0x06000426 RID: 1062 RVA: 0x0002529F File Offset: 0x0002349F
	// (set) Token: 0x06000427 RID: 1063 RVA: 0x000252A7 File Offset: 0x000234A7
	public float SmoothRate
	{
		get
		{
			return this._smoothRate;
		}
		set
		{
			this._smoothRate = value;
		}
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x000252B0 File Offset: 0x000234B0
	private void Awake()
	{
		this._vehicle = base.GetComponent<AutonomousVehicle>();
		if (this._vehicle == null)
		{
			UnityEngine.Object.Destroy(this);
			throw new Exception("Missing vehicle, cannot continue");
		}
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x000252EC File Offset: 0x000234EC
	private void Update()
	{
		if (this._vehicle.CanMove && this._vehicle.LastRawForce != Vector3.zero)
		{
			this._smoothed = OpenSteerUtility.blendIntoAccumulator(this._smoothRate, this._vehicle.LastRawForce, this._smoothed);
			base.transform.LookAt(base.transform.position + this._smoothed);
		}
	}

	// Token: 0x04000474 RID: 1140
	private AutonomousVehicle _vehicle;

	// Token: 0x04000475 RID: 1141
	private Vector3 _smoothed = Vector3.zero;

	// Token: 0x04000476 RID: 1142
	[SerializeField]
	private float _smoothRate = 0.1f;
}
