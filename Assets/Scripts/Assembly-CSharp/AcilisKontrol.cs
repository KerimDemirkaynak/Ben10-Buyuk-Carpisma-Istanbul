using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class AcilisKontrol : MonoBehaviour
{
	// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
	[DebuggerHidden]
	public void Start()
	{
		PlayerPrefs.SetString("username", "Ben10Player");
		PlayerPrefs.SetString("password", "dummy_pass");
		PlayerPrefs.SetString("hwid", "dummy_hwid");
		PlayerPrefs.SetInt("i", 4);
		Application.LoadLevel(this.nextLevel);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020AC File Offset: 0x000002AC
	public void Update()
	{
		if (this._shouldQuit && Input.anyKeyDown)
		{
			Application.Quit();
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000020C8 File Offset: 0x000002C8
	public void OnGUI()
	{
		if (this.bg != null)
		{
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), this.bg, ScaleMode.ScaleToFit);
		}
	}

	// Token: 0x04000001 RID: 1
	public Texture2D bg;

	// Token: 0x04000002 RID: 2
	public string nextLevel;

	// Token: 0x04000003 RID: 3
	private FileInfo _theSourceFile;

	// Token: 0x04000004 RID: 4
	private StreamReader _reader;

	// Token: 0x04000005 RID: 5
	private bool _shouldQuit;
}
