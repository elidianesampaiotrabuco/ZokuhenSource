using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000013 RID: 19
	public class AaronItemHotspot : MonoBehaviour, IClickable<int>
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00005678 File Offset: 0x00003878
		public bool ClickableHidden()
		{
			return false;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000568C File Offset: 0x0000388C
		public bool ClickableRequiresNormalHeight()
		{
			return false;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000569F File Offset: 0x0000389F
		public void ClickableSighted(int player)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000056A2 File Offset: 0x000038A2
		public void ClickableUnsighted(int player)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000056A8 File Offset: 0x000038A8
		public void Clicked(int playerNumber)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(playerNumber);
			if (player.itm.items[player.itm.selectedItem].itemType == 6)
			{
				player.itm.RemoveItem(player.itm.selectedItem);
				this.InsertItem(player, player.ec);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000570F File Offset: 0x0000390F
		public void InsertItem(PlayerManager player, EnvironmentController ec)
		{
			this.aaron.AudioManager.PlayRandomAudio(this.aaron.donatedAudio);
			player.itm.AddItem(WeightedSelection<ItemObject>.RandomSelection(this.aaron.lootTable));
		}

		// Token: 0x04000033 RID: 51
		public Aaron aaron;
	}
}
