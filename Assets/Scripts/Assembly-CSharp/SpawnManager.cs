using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000059 RID: 89
public class SpawnManager : MonoBehaviour
{
	// Token: 0x06000175 RID: 373 RVA: 0x0000AA38 File Offset: 0x00008C38
	public void Start()
	{
		if (this.spawners.Length == 0)
		{
			return;
		}
		this._spawnedMobs = new Dictionary<GameObject, int>();
		if (this.waves.Length > 0)
		{
			this._zorlukThreshold = this.waves[0].spawns.Max((SpawnManager.SpawnableData mob) => mob.zorlukPuani);
		}
		this._bossTimer = this.bossTimer;
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000AAB0 File Offset: 0x00008CB0
	public void Update()
	{
		if (this.boss != null)
		{
			this._bossTimer -= Time.deltaTime;
			if (this._bossTimer <= 0f)
			{
				if (UnityEngine.Object.FindObjectsOfType(typeof(BossDriver)).Length < 5)
				{
					GameObject gameObject = this.spawners[UnityEngine.Random.Range(0, this.spawners.Length)];
					if (Physics.Linecast(gameObject.transform.position, Camera.main.transform.position))
					{
						GameObject gameObject2 = UnityEngine.Object.Instantiate(this.boss, gameObject.transform.position, Quaternion.identity) as GameObject;
						if (gameObject2 != null)
						{
							gameObject2.GetComponent<SteerForTarget>().Target = this.player.transform;
						}
						this._bossTimer = this.bossTimer * 0.8f;
						if (this._bossTimer <= 5f)
						{
							this._bossTimer = 5f;
						}
						this.bossTimer = this._bossTimer;
					}
				}
				else
				{
					this.bossTimer = this._bossTimer;
				}
			}
		}
		this._lastSpawn += Time.deltaTime;
		if (this._lastSpawn < this.minimumSpawnInterval)
		{
			return;
		}
		this._anlikZorluk = this._spawnedMobs.Sum((KeyValuePair<GameObject, int> mob) => mob.Value);
		if (this.waves.Length <= this._currentWave)
		{
			this._currentWave--;
			this.waves[this._currentWave].maksimumZorluk = Mathf.FloorToInt((float)this.waves[this._currentWave].maksimumZorluk * this.maksZorlukArtisi);
			this.waves[this._currentWave].toplamZorluk = Mathf.FloorToInt((float)this.waves[this._currentWave].toplamZorluk * this.toplamZorlukArtisi);
			return;
		}
		if (this._guncelToplamZorluk < this.waves[this._currentWave].toplamZorluk)
		{
			if (this._anlikZorluk <= this.waves[this._currentWave].maksimumZorluk - this._zorlukThreshold)
			{
				GameObject gameObject3 = this.spawners[UnityEngine.Random.Range(0, this.spawners.Length)];
				if (Physics.Linecast(gameObject3.transform.position, Camera.main.transform.position))
				{
					SpawnManager.SpawnableData spawnableData = this.waves[this._currentWave].spawns[UnityEngine.Random.Range(0, this.waves[this._currentWave].spawns.Length)];
					SpawnManager.SpawnableData spawnableData2 = new SpawnManager.SpawnableData
					{
						spawn = (UnityEngine.Object.Instantiate(spawnableData.spawn, gameObject3.transform.position, Quaternion.identity) as GameObject),
						zorlukPuani = spawnableData.zorlukPuani
					};
					if (spawnableData2.spawn != null)
					{
						Spawnable spawnable = spawnableData2.spawn.AddComponent<Spawnable>();
						spawnable.manager = this;
						spawnable.hud = this.hudObject.GetComponent<HUDGUI>();
						spawnable.kazandirdigiPuan = spawnableData.kazandirdigiPuan;
						this._spawnedMobs.Add(spawnableData2.spawn, spawnableData2.zorlukPuani);
						this._guncelToplamZorluk += spawnableData2.zorlukPuani;
						this._anlikZorluk += spawnableData2.zorlukPuani;
					}
					this._lastSpawn = 0f;
				}
			}
		}
		else
		{
			this._currentWave++;
			if (this.waves.Length > this._currentWave)
			{
				this._zorlukThreshold = this.waves[this._currentWave].spawns.Max((SpawnManager.SpawnableData mob) => mob.zorlukPuani);
			}
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000AE7F File Offset: 0x0000907F
	public void OnMobDeath(GameObject sender)
	{
		if (sender != null)
		{
			this._spawnedMobs.Remove(sender);
		}
	}

	// Token: 0x04000235 RID: 565
	public float minimumSpawnInterval = 1f;

	// Token: 0x04000236 RID: 566
	public HUDGUI hudObject;

	// Token: 0x04000237 RID: 567
	public GameObject[] spawners;

	// Token: 0x04000238 RID: 568
	public SpawnManager.Wave[] waves;

	// Token: 0x04000239 RID: 569
	public float maksZorlukArtisi = 1.1f;

	// Token: 0x0400023A RID: 570
	public float toplamZorlukArtisi = 1.2f;

	// Token: 0x0400023B RID: 571
	public GameObject player;

	// Token: 0x0400023C RID: 572
	public GameObject boss;

	// Token: 0x0400023D RID: 573
	public float bossTimer = 300f;

	// Token: 0x0400023E RID: 574
	private int _zorlukThreshold;

	// Token: 0x0400023F RID: 575
	private float _lastSpawn;

	// Token: 0x04000240 RID: 576
	private Dictionary<GameObject, int> _spawnedMobs;

	// Token: 0x04000241 RID: 577
	private int _anlikZorluk;

	// Token: 0x04000242 RID: 578
	private int _currentWave;

	// Token: 0x04000243 RID: 579
	private int _guncelToplamZorluk;

	// Token: 0x04000244 RID: 580
	private float _bossTimer;

	// Token: 0x0200005A RID: 90
	[Serializable]
	public class SpawnableData
	{
		// Token: 0x04000248 RID: 584
		public GameObject spawn;

		// Token: 0x04000249 RID: 585
		public int zorlukPuani;

		// Token: 0x0400024A RID: 586
		public int kazandirdigiPuan;
	}

	// Token: 0x0200005B RID: 91
	[Serializable]
	public class Wave
	{
		// Token: 0x0400024B RID: 587
		public int maksimumZorluk;

		// Token: 0x0400024C RID: 588
		public int toplamZorluk;

		// Token: 0x0400024D RID: 589
		public SpawnManager.SpawnableData[] spawns;
	}
}
