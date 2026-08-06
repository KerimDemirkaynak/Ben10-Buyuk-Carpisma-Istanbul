using System;
using System.Collections.Generic;
using System.Linq;
using C5;
using UnityEngine;
using UnitySteer;

// Token: 0x02000062 RID: 98
public class TalesAstarSeeker : MonoBehaviour
{
	// Token: 0x0600019A RID: 410 RVA: 0x0000B8E8 File Offset: 0x00009AE8
	public void Start()
	{
		this._player = GameObject.Find("Player");
		this._transform = base.transform;
		this._area = (UnityEngine.Object.FindObjectOfType(typeof(TalesPathArea)) as TalesPathArea);
		if (this._area == null)
		{
			Debug.LogError("Can't find any path areas, disabling.");
			base.enabled = false;
		}
		this._sfpath = base.GetComponent<SteerForPathSimplified>();
		this._sfpoint = base.GetComponent<SteerForPoint>();
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000B968 File Offset: 0x00009B68
	public void Update()
	{
		this._lastSearch += Time.deltaTime;
		if (this._lastSearch >= this.searchPeriod * 2f)
		{
			if (Physics.Linecast(this._transform.position + this._stepOffset, this._player.transform.position + this._stepOffset, ~(1 << LayerMask.NameToLayer("Mob") | 1 << LayerMask.NameToLayer("Player"))))
			{
				this._path = this._area.GetPath(this._transform.position, this._player.transform.position);
				if (this._path != null && this._path.path.Count > 1)
				{
					List<Vector3> list = (from talesNode in this._path.path
					select talesNode.position).ToList<Vector3>();
					ArrayList<Vector3> arrayList = new ArrayList<Vector3>();
					foreach (Vector3 item in list)
					{
						arrayList.Add(item);
					}
					Vector3Pathway path = new Vector3Pathway(arrayList, 1f, false);
					this._sfpath.Path = path;
					this._sfpoint.TargetPoint = this._transform.position;
				}
				this._lastSearch = UnityEngine.Random.Range(0f, this.searchPeriod);
			}
			else
			{
				this._sfpath.Path = null;
				this._sfpoint.TargetPoint = this._player.transform.position;
				this._lastSearch = this.searchPeriod;
			}
		}
	}

	// Token: 0x04000260 RID: 608
	public float searchPeriod = 1f;

	// Token: 0x04000261 RID: 609
	private Transform _transform;

	// Token: 0x04000262 RID: 610
	private GameObject _player;

	// Token: 0x04000263 RID: 611
	private TalesPathArea _area;

	// Token: 0x04000264 RID: 612
	private float _lastSearch;

	// Token: 0x04000265 RID: 613
	private TalesAstarPath _path;

	// Token: 0x04000266 RID: 614
	private readonly Vector3 _stepOffset = new Vector3(0f, 1f, 0f);

	// Token: 0x04000267 RID: 615
	private SteerForPathSimplified _sfpath;

	// Token: 0x04000268 RID: 616
	private SteerForPoint _sfpoint;
}
