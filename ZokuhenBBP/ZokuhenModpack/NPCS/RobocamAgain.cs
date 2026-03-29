using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200005C RID: 92
	public class RobocamAgain : CustomNPC
	{
		// Token: 0x06000168 RID: 360 RVA: 0x0000AE72 File Offset: 0x00009072
		public void SetupPrefab()
		{
			this.theCamera = base.gameObject.AddComponent<Camera>();
			this.theCamera.forceIntoRenderTexture = true;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000AE94 File Offset: 0x00009094
		public override void Initialize()
		{
			base.Initialize();
			this.targetTexture = new RenderTexture(this.theCamera.activeTexture);
			this.targetTexture.name = string.Format("Robocam {0} Viewpoint", this.targetTexture.GetHashCode());
		}

		// Token: 0x040000DA RID: 218
		public Camera theCamera;

		// Token: 0x040000DB RID: 219
		public RenderTexture targetTexture;
	}
}
