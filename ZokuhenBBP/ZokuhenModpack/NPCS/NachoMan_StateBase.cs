using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200003F RID: 63
	public class NachoMan_StateBase : NpcState
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000920D File Offset: 0x0000740D
		public NachoMan_StateBase(NachoMan nachoMan) : base(nachoMan)
		{
			this.nachoMan = nachoMan;
		}

		// Token: 0x040000A3 RID: 163
		protected NachoMan nachoMan;
	}
}
