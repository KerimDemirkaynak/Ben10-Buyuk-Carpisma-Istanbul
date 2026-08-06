using System;
using UnityEngine;

// Token: 0x02000014 RID: 20
public class Debuffer : MonoBehaviour
{
	// Token: 0x0600004A RID: 74 RVA: 0x00004165 File Offset: 0x00002365
	public void Start()
	{
		this._player = GameObject.Find("Player");
		this._transform = base.transform;
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00004184 File Offset: 0x00002384
	public void Update()
	{
		this._lastPulse += Time.deltaTime;
		if (this._lastPulse < this.pulsePeriod)
		{
			return;
		}
		this._player.GetComponent<Rigidbody>().drag = ((Vector3.Distance(this._player.transform.position, this._transform.position) >= this.radius) ? 0f : this.drag);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00004200 File Offset: 0x00002400
	public void OnDrawGizmosSelected()
	{
		if (!this.drawGizmos)
		{
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, this.radius);
	}

	// Token: 0x0400008F RID: 143
	public float radius = 5f;

	// Token: 0x04000090 RID: 144
	public float drag = 20f;

	// Token: 0x04000091 RID: 145
	public float pulsePeriod = 0.5f;

	// Token: 0x04000092 RID: 146
	private Debuffer.DebufferState _state;

	// Token: 0x04000093 RID: 147
	public bool drawGizmos;

	// Token: 0x04000094 RID: 148
	private GameObject _player;

	// Token: 0x04000095 RID: 149
	private float _lastPulse;

	// Token: 0x04000096 RID: 150
	private Transform _transform;

	// Token: 0x02000015 RID: 21
	private enum DebufferState
	{
		// Token: 0x04000098 RID: 152
		Wandering,
		// Token: 0x04000099 RID: 153
		Deploying,
		// Token: 0x0400009A RID: 154
		Deployed
	}
}
