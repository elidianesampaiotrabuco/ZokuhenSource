using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200002A RID: 42
	public class Shapy : CustomNPC, IEntityTrigger
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00007E13 File Offset: 0x00006013
		public override void Initialize()
		{
			base.Initialize();
			this.npcsOnLevel = this.ec.Npcs.ToArray();
		}

		// Token: 0x0400007E RID: 126
		public NPC[] npcsOnLevel;
	}
}
