using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200000E RID: 14
	public class Plasma_StateBase : NpcState
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00005240 File Offset: 0x00003440
		public Plasma_StateBase(Plasma plasma) : base(plasma)
		{
			this.plasma = plasma;
		}

		// Token: 0x04000027 RID: 39
		protected Plasma plasma;
	}
}
