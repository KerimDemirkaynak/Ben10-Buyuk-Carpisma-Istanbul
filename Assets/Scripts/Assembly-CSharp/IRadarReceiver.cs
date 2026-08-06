using System;
using UnityEngine;

// Token: 0x020000AD RID: 173
public interface IRadarReceiver
{
	// Token: 0x0600042A RID: 1066
	void OnRadarEnter(Collider other, Radar sender);

	// Token: 0x0600042B RID: 1067
	void OnRadarExit(Collider other, Radar sender);

	// Token: 0x0600042C RID: 1068
	void OnRadarStay(Collider other, Radar sender);
}
