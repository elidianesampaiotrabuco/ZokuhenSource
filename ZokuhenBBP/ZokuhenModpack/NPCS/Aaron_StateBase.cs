using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000011 RID: 17
	public class Aaron_StateBase : NpcState
	{
		// Token: 0x06000045 RID: 69 RVA: 0x000054C9 File Offset: 0x000036C9
		public Aaron_StateBase(Aaron aaron) : base(aaron)
		{
			this.aaron = aaron;
		}

		// Token: 0x0400002F RID: 47
		protected Aaron aaron;
	}
}
