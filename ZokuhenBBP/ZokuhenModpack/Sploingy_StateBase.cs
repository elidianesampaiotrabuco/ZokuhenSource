using System;

namespace ZokuhenModpack
{
	// Token: 0x02000019 RID: 25
	public class Sploingy_StateBase : NpcState
	{
		// Token: 0x0600006B RID: 107 RVA: 0x00006324 File Offset: 0x00004524
		public Sploingy_StateBase(Sploingy sploingy) : base(sploingy)
		{
			this.sploingy = sploingy;
		}

		// Token: 0x04000049 RID: 73
		protected Sploingy sploingy;
	}
}
