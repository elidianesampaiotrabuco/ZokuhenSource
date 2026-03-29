using System;
using UnityEngine;

namespace ZokuhenModpack
{
	// Token: 0x02000033 RID: 51
	public class LayerStuffs
	{
		// Token: 0x0400008A RID: 138
		public static readonly LayerMask windowLayer = LayerMask.NameToLayer("Window");

		// Token: 0x0400008B RID: 139
		public static readonly LayerMask billboardLayer = LayerMask.NameToLayer("Billboard");

		// Token: 0x0400008C RID: 140
		public static readonly LayerMask iClickableLayer = LayerMask.NameToLayer("ClickableCollidableEntities");

		// Token: 0x0400008D RID: 141
		public static readonly LayerMask ignoreRaycast = LayerMask.NameToLayer("Ignore Raycast");

		// Token: 0x0400008E RID: 142
		public static readonly LayerMask blockRaycast = LayerMask.NameToLayer("Block Raycast");

		// Token: 0x0400008F RID: 143
		public static readonly LayerMask standardEntities = LayerMask.NameToLayer("StandardEntities");

		// Token: 0x04000090 RID: 144
		public static readonly LayerMask map = LayerMask.NameToLayer("Map");

		// Token: 0x04000091 RID: 145
		public static readonly LayerMask ui = LayerMask.NameToLayer("UI");
	}
}
