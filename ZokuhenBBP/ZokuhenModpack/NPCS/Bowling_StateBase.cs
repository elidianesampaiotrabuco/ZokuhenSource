using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200000A RID: 10
	public class Bowling_StateBase : NpcState
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00004912 File Offset: 0x00002B12
		public Bowling_StateBase(BowlingNPC terrence) : base(terrence)
		{
			this.terrence = terrence;
		}

		// Token: 0x0400001C RID: 28
		protected BowlingNPC terrence;
	}
}
