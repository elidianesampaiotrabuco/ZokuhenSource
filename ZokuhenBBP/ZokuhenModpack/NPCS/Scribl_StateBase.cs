using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000045 RID: 69
	public class Scribl_StateBase : NpcState
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00009423 File Offset: 0x00007623
		public Scribl_StateBase(Scribl scribl) : base(scribl)
		{
			this.scribl = scribl;
		}

		// Token: 0x040000A8 RID: 168
		protected Scribl scribl;
	}
}
