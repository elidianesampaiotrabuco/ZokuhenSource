using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200001D RID: 29
	public class Megan_StateBase : NpcState
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00006A87 File Offset: 0x00004C87
		public Megan_StateBase(Megan megan) : base(megan)
		{
			this.megan = megan;
		}

		// Token: 0x04000057 RID: 87
		protected Megan megan;
	}
}
