using System;
using System.Collections;
using System.Linq;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class KameraGezdiren : MonoBehaviour
{
	// Token: 0x060000E4 RID: 228 RVA: 0x000073FC File Offset: 0x000055FC
	private void Start()
	{
		iTween.MoveTo(base.gameObject, new Hashtable
		{
			{
				"path",
				this.movePath
			},
			{
				"orienttopath",
				true
			},
			{
				"lookahead",
				0.1f
			},
			{
				"axis",
				"y"
			},
			{
				"speed",
				this.speed
			},
			{
				"easetype",
				iTween.EaseType.linear
			},
			{
				"delay",
				1f
			},
			{
				"looktime",
				2f
			}
		});
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x000074B4 File Offset: 0x000056B4
	private void OnDrawGizmos()
	{
		if (this.movePath != null)
		{
			if (!this.movePath.Any((Transform tr1) => tr1 == null))
			{
				iTween.DrawPath(this.movePath, Color.green);
			}
		}
	}

	// Token: 0x04000160 RID: 352
	public Transform[] movePath;

	// Token: 0x04000161 RID: 353
	public float speed = 15f;

	// Token: 0x04000162 RID: 354
	private float _elapsedTime;
}
