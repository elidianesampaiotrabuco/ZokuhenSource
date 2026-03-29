using System;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class ItemDegarbager : MonoBehaviour, IClickable<int>
{
	// Token: 0x06000099 RID: 153 RVA: 0x0000749C File Offset: 0x0000569C
	public bool ClickableHidden()
	{
		return false;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x000074B0 File Offset: 0x000056B0
	public bool ClickableRequiresNormalHeight()
	{
		return true;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x000074C3 File Offset: 0x000056C3
	public void ClickableSighted(int player)
	{
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000074C6 File Offset: 0x000056C6
	public void ClickableUnsighted(int player)
	{
	}

	// Token: 0x0600009D RID: 157 RVA: 0x000074CC File Offset: 0x000056CC
	public void Clicked(int player)
	{
		PlayerManager player2 = Singleton<CoreGameManager>.Instance.GetPlayer(player);
		ItemManager itm = player2.itm;
		for (int i = 0; i < itm.items.Length; i++)
		{
			if (itm.items[i].itemType == 0)
			{
				itm.SetItem(WeightedSelection<ItemObject>.RandomSelection(this.lootTable), i);
			}
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00007532 File Offset: 0x00005732
	private void Start()
	{
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00007535 File Offset: 0x00005735
	private void Update()
	{
	}

	// Token: 0x0400006C RID: 108
	public WeightedItemObject[] lootTable;
}
