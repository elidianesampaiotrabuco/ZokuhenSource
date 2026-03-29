using System;

namespace Zokuhen.CustomItems
{
	// Token: 0x02000037 RID: 55
	public class ITM_Crate : Item
	{
		// Token: 0x060000DE RID: 222 RVA: 0x000088A4 File Offset: 0x00006AA4
		public override bool Use(PlayerManager pm)
		{
			return false;
		}

		// Token: 0x04000099 RID: 153
		public WeightedItemObject[] lootTable;
	}
}
