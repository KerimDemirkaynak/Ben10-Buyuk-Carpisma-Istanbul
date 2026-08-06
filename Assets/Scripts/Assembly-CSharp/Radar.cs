using System;
using C5;
using UnityEngine;
using UnitySteer;
using UnitySteer.Helpers;

// Token: 0x02000098 RID: 152
public class Radar : MonoBehaviour, ITick
{
	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000383 RID: 899 RVA: 0x000237A5 File Offset: 0x000219A5
	public IList<Collider> Detected
	{
		get
		{
			this.ExecuteRadar();
			return this._detected;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000384 RID: 900 RVA: 0x000237B3 File Offset: 0x000219B3
	// (set) Token: 0x06000385 RID: 901 RVA: 0x000237BB File Offset: 0x000219BB
	public bool DetectDisabledVehicles
	{
		get
		{
			return this._detectDisabledVehicles;
		}
		set
		{
			this._detectDisabledVehicles = value;
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000386 RID: 902 RVA: 0x000237C4 File Offset: 0x000219C4
	public IList<Obstacle> Obstacles
	{
		get
		{
			this.ExecuteRadar();
			return new GuardedList<Obstacle>(this._obstacles);
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000387 RID: 903 RVA: 0x000237D7 File Offset: 0x000219D7
	// (set) Token: 0x06000388 RID: 904 RVA: 0x000237DF File Offset: 0x000219DF
	public SteeringEventHandler<Radar> OnDetected
	{
		get
		{
			return this._onDetected;
		}
		set
		{
			this._onDetected = value;
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000389 RID: 905 RVA: 0x000237E8 File Offset: 0x000219E8
	public Vehicle Vehicle
	{
		get
		{
			return this._vehicle;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x0600038A RID: 906 RVA: 0x000237F0 File Offset: 0x000219F0
	public IList<Vehicle> Vehicles
	{
		get
		{
			this.ExecuteRadar();
			return new GuardedList<Vehicle>(this._vehicles);
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x0600038B RID: 907 RVA: 0x00023803 File Offset: 0x00021A03
	// (set) Token: 0x0600038C RID: 908 RVA: 0x0002380B File Offset: 0x00021A0B
	public LayerMask ObstacleLayer
	{
		get
		{
			return this._obstacleLayer;
		}
		set
		{
			this._obstacleLayer = value;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x0600038D RID: 909 RVA: 0x00023814 File Offset: 0x00021A14
	// (set) Token: 0x0600038E RID: 910 RVA: 0x0002381C File Offset: 0x00021A1C
	public ObstacleFactory ObstacleFactory
	{
		get
		{
			return this._obstacleFactory;
		}
		set
		{
			this._obstacleFactory = value;
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x0600038F RID: 911 RVA: 0x00023825 File Offset: 0x00021A25
	// (set) Token: 0x06000390 RID: 912 RVA: 0x0002382D File Offset: 0x00021A2D
	public LayerMask LayersChecked
	{
		get
		{
			return this._layersChecked;
		}
		set
		{
			this._layersChecked = value;
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x06000391 RID: 913 RVA: 0x00023836 File Offset: 0x00021A36
	public Tick Tick
	{
		get
		{
			return this._tick;
		}
	}

	// Token: 0x06000392 RID: 914 RVA: 0x0002383E File Offset: 0x00021A3E
	protected virtual void Awake()
	{
		this._vehicle = base.GetComponent<Vehicle>();
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0002384C File Offset: 0x00021A4C
	private void ExecuteRadar()
	{
		if (this._tick.ShouldTick())
		{
			this._detected = this.Detect();
			this.FilterDetected();
			if (this._onDetected != null)
			{
				this._onDetected(new SteeringEvent<Radar>(null, "detect", this));
			}
		}
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0002389D File Offset: 0x00021A9D
	protected virtual IList<Collider> Detect()
	{
		return new ArrayList<Collider>();
	}

	// Token: 0x06000395 RID: 917 RVA: 0x000238A4 File Offset: 0x00021AA4
	protected virtual void FilterDetected()
	{
		this._vehicles.Clear();
		this._obstacles.Clear();
		foreach (Collider collider in this._detected)
		{
			Vehicle component = collider.gameObject.GetComponent<Vehicle>();
			if (component != null && (component.enabled || this._detectDisabledVehicles) && collider.gameObject != base.gameObject)
			{
				this._vehicles.Add(component);
			}
			if (this.ObstacleFactory != null && (1 << collider.gameObject.layer & this.ObstacleLayer) > 0)
			{
				Obstacle item = this.ObstacleFactory(collider.gameObject);
				this._obstacles.Add(item);
			}
		}
	}

	// Token: 0x04000437 RID: 1079
	private SteeringEventHandler<Radar> _onDetected;

	// Token: 0x04000438 RID: 1080
	[SerializeField]
	private bool _detectDisabledVehicles;

	// Token: 0x04000439 RID: 1081
	[SerializeField]
	private Tick _tick;

	// Token: 0x0400043A RID: 1082
	[SerializeField]
	private LayerMask _obstacleLayer;

	// Token: 0x0400043B RID: 1083
	[SerializeField]
	private LayerMask _layersChecked;

	// Token: 0x0400043C RID: 1084
	private IList<Collider> _detected;

	// Token: 0x0400043D RID: 1085
	private IList<Vehicle> _vehicles = new ArrayList<Vehicle>();

	// Token: 0x0400043E RID: 1086
	private IList<Obstacle> _obstacles = new ArrayList<Obstacle>();

	// Token: 0x0400043F RID: 1087
	private ObstacleFactory _obstacleFactory;

	// Token: 0x04000440 RID: 1088
	private Vehicle _vehicle;
}
