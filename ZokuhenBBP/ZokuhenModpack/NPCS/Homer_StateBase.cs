using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000066 RID: 102
	public class Homer_StateBase : NpcState
	{
		// Token: 0x06000188 RID: 392 RVA: 0x0000B313 File Offset: 0x00009513
		public Homer_StateBase(Homer homer) : base(homer)
		{
			this.homer = homer;
		}

		// Token: 0x040000E4 RID: 228
		protected Homer homer;
	}
}
