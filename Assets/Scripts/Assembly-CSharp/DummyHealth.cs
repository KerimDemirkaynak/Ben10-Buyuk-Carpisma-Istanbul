using System;
using UnityEngine;

// Token: 0x02000019 RID: 25
internal class DummyHealth : MobHealth
{
	// Token: 0x06000058 RID: 88 RVA: 0x0000456C File Offset: 0x0000276C
	public override void Die()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(this.ragdoll, base.transform.position, base.transform.rotation) as GameObject;
		if (gameObject != null && gameObject.GetComponent<Rigidbody>() != null)
		{
			gameObject.GetComponent<Rigidbody>().AddRelativeForce(0f, UnityEngine.Random.Range(30f, 50f), (float)UnityEngine.Random.Range(-50, -30), ForceMode.Impulse);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000037C7 File Offset: 0x000019C7
	public override void OnHit()
	{
	}

	// Token: 0x040000A8 RID: 168
	public GameObject ragdoll;
}
