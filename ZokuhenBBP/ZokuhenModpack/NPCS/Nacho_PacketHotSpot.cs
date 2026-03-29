using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000042 RID: 66
	public class Nacho_PacketHotSpot : MonoBehaviour, IClickable<int>
	{
		// Token: 0x06000101 RID: 257 RVA: 0x0000935C File Offset: 0x0000755C
		public bool ClickableHidden()
		{
			return false;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00009370 File Offset: 0x00007570
		public bool ClickableRequiresNormalHeight()
		{
			return false;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00009383 File Offset: 0x00007583
		public void ClickableSighted(int player)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00009386 File Offset: 0x00007586
		public void ClickableUnsighted(int player)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00009389 File Offset: 0x00007589
		public void Clicked(int playerNumber)
		{
			this.nachoMan.HotspotSelected(this.dir, playerNumber);
		}

		// Token: 0x040000A5 RID: 165
		public NachoMan nachoMan;

		// Token: 0x040000A6 RID: 166
		public Direction dir;
	}
}
