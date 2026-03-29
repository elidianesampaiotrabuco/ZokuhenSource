using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000061 RID: 97
	public class Proxy_StateBase : NpcState
	{
		// Token: 0x06000178 RID: 376 RVA: 0x0000B0D7 File Offset: 0x000092D7
		public Proxy_StateBase(Proxy proxy) : base(proxy)
		{
			this.proxy = proxy;
		}

		// Token: 0x040000E0 RID: 224
		protected Proxy proxy;
	}
}
