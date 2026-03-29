using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200004D RID: 77
	public class Forgotten_StateBase : NpcState
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00009B32 File Offset: 0x00007D32
		public Forgotten_StateBase(Forgotten forgotten) : base(forgotten)
		{
			this.forgotten = forgotten;
		}

		// Token: 0x040000B0 RID: 176
		protected Forgotten forgotten;
	}
}
