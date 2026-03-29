using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200003A RID: 58
	public class Blooper_StateBase : NpcState
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00008C1C File Offset: 0x00006E1C
		public Blooper_StateBase(Blooper blooper) : base(blooper)
		{
			this.blooper = blooper;
		}

		// Token: 0x0400009C RID: 156
		protected Blooper blooper;
	}
}
