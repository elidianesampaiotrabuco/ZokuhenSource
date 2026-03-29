using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200002B RID: 43
	public class Shapy_StateBase : NpcState
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00007E3B File Offset: 0x0000603B
		public Shapy_StateBase(Shapy shapy) : base(shapy)
		{
			this.shapy = shapy;
		}

		// Token: 0x0400007F RID: 127
		protected Shapy shapy;
	}
}
