using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000005 RID: 5
	public class MrCrateItemhotspot : MonoBehaviour, IClickable<int>
	{
		// Token: 0x06000019 RID: 25 RVA: 0x000047E0 File Offset: 0x000029E0
		public bool ClickableHidden()
		{
			return false;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000047F4 File Offset: 0x000029F4
		public bool ClickableRequiresNormalHeight()
		{
			return false;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004807 File Offset: 0x00002A07
		public void ClickableSighted(int player)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000480A File Offset: 0x00002A0A
		public void ClickableUnsighted(int player)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000480D File Offset: 0x00002A0D
		public void Clicked(int playerNumber)
		{
			this.crate.CrateReceive(playerNumber);
		}

		// Token: 0x0400001A RID: 26
		public MrCrate crate;
	}
}
