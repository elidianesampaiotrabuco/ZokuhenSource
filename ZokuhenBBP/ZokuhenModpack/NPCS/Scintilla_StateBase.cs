using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000016 RID: 22
	public class Scintilla_StateBase : NpcState
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00005BDD File Offset: 0x00003DDD
		public Scintilla_StateBase(Scintilla scintilla) : base(scintilla)
		{
			this.scintilla = scintilla;
		}

		// Token: 0x0400003C RID: 60
		protected Scintilla scintilla;
	}
}
