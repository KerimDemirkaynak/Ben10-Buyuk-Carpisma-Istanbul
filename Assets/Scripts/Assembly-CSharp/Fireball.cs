using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class Fireball : MonoBehaviour
{
	// Token: 0x06000093 RID: 147 RVA: 0x00005ACC File Offset: 0x00003CCC
	public void Start()
	{
		base.GetComponent<Rigidbody>().AddForce(base.transform.forward * this.speed, ForceMode.Impulse);
		if (this.ses != null)
		{
			Camera.main.GetComponent<AudioSource>().PlayOneShot(this.ses);
		}
		UnityEngine.Object.Destroy(base.gameObject, this.maxLife);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00005B34 File Offset: 0x00003D34
	public void OnCollisionEnter(Collision col)
	{
		Collider[] source = Physics.OverlapSphere(base.transform.position, this.explosionRadius, 1 << LayerMask.NameToLayer("Mob"));
		foreach (MobHealth mobHealth in from mobCol in source
		select mobCol.GetComponent<MobHealth>() into hp
		where hp != null
		select hp)
		{
			mobHealth.Damage(this.damage);
		}
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			transform.parent = null;
		}
		if (this.spark != null)
		{
			UnityEngine.Object.Instantiate(this.spark, base.transform.position, base.transform.rotation);
		}
		else
		{
			Debug.LogError("Spark not set.");
		}
		this.lightObject.GetComponent<IsikKarartici>().shouldDie = true;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00005CC4 File Offset: 0x00003EC4
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, this.explosionRadius);
	}

	// Token: 0x040000FB RID: 251
	public float speed = 1f;

	// Token: 0x040000FC RID: 252
	public int damage = 5;

	// Token: 0x040000FD RID: 253
	public float maxLife = 20f;

	// Token: 0x040000FE RID: 254
	public GameObject spark;

	// Token: 0x040000FF RID: 255
	public GameObject lightObject;

	// Token: 0x04000100 RID: 256
	public float explosionRadius = 1f;

	// Token: 0x04000101 RID: 257
	public AudioClip ses;

	// Token: 0x04000102 RID: 258
	private Transform _player;
}
