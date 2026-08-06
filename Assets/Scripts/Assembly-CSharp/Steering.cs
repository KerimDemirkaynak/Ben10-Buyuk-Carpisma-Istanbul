using System;
using UnityEngine;
using UnitySteer.Helpers;

// Token: 0x020000AA RID: 170
public class Steering : MonoBehaviour, ITick
{
	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00024BA0 File Offset: 0x00022DA0
	public Vector3 Force
	{
		get
		{
			if (this.Tick.ShouldTick())
			{
				this._force = this.CalculateForce();
			}
			if (this._force != Vector3.zero)
			{
				this.ReportedArrival = false;
			}
			else if (!this.ReportedArrival)
			{
				this.ReportedArrival = true;
				if (this.OnArrival != null)
				{
					SteeringEvent<Vehicle> steeringEvent = new SteeringEvent<Vehicle>(this, "arrived", this.Vehicle);
					this.OnArrival(steeringEvent);
					if (steeringEvent.Action == "retry")
					{
						this._force = this.CalculateForce();
					}
				}
			}
			return this._force;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00024C4C File Offset: 0x00022E4C
	// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00024C54 File Offset: 0x00022E54
	public SteeringEventHandler<Vehicle> OnArrival { get; set; }

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00024C5D File Offset: 0x00022E5D
	// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00024C65 File Offset: 0x00022E65
	public bool ReportedArrival { get; protected set; }

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00024C6E File Offset: 0x00022E6E
	public Vector3 WeighedForce
	{
		get
		{
			return this.Force * this._weight;
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00024C81 File Offset: 0x00022E81
	public Tick Tick
	{
		get
		{
			return this._tick;
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00024C89 File Offset: 0x00022E89
	public Vehicle Vehicle
	{
		get
		{
			return this._vehicle;
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00024C91 File Offset: 0x00022E91
	// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00024C99 File Offset: 0x00022E99
	public float Weight
	{
		get
		{
			return this._weight;
		}
		set
		{
			this._weight = value;
		}
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x00024CA2 File Offset: 0x00022EA2
	protected void Start()
	{
		this._vehicle = base.GetComponent<Vehicle>();
		this.ReportedArrival = true;
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x0002402B File Offset: 0x0002222B
	protected virtual Vector3 CalculateForce()
	{
		return Vector3.zero;
	}

	// Token: 0x0400045E RID: 1118
	public const string STEERING_MESSAGE = "Steering";

	// Token: 0x0400045F RID: 1119
	public const string ACTION_RETRY = "retry";

	// Token: 0x04000460 RID: 1120
	private Vector3 _force = Vector3.zero;

	// Token: 0x04000461 RID: 1121
	private Vehicle _vehicle;

	// Token: 0x04000462 RID: 1122
	[SerializeField]
	private Tick _tick;

	// Token: 0x04000463 RID: 1123
	[SerializeField]
	private float _weight = 5f;
}
