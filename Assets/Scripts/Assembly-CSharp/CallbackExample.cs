using System;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class CallbackExample : MonoBehaviour
{
	// Token: 0x06000221 RID: 545 RVA: 0x00010B54 File Offset: 0x0000ED54
	private void PlaySound(string volume)
	{
		Debug.Log("called back");
		base.GetComponent<AudioSource>().volume = float.Parse(volume);
		base.GetComponent<AudioSource>().Play();
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00010B87 File Offset: 0x0000ED87
	private void ChangeToYellow()
	{
		base.GetComponent<Renderer>().material.color = Color.yellow;
	}
}
