using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200005E RID: 94
	public class Glerp_StateBase : NpcState
	{
		// Token: 0x0600016F RID: 367 RVA: 0x0000AF79 File Offset: 0x00009179
		public Glerp_StateBase(Glerp glerp) : base(glerp)
		{
			this.glerp = glerp;
		}

		// Token: 0x040000DE RID: 222
		protected Glerp glerp;
	}
}
