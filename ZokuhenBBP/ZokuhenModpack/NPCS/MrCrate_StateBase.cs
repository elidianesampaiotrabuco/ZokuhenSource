using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000006 RID: 6
	public class MrCrate_StateBase : NpcState
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00004825 File Offset: 0x00002A25
		public MrCrate_StateBase(MrCrate mrCrate) : base(mrCrate)
		{
			this.mrCrate = mrCrate;
		}

		// Token: 0x0400001B RID: 27
		protected MrCrate mrCrate;
	}
}
