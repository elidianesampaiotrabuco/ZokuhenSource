using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200003D RID: 61
	public class Blooper_Popout : Blooper_StateBase
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00008D48 File Offset: 0x00006F48
		public Blooper_Popout(Blooper blooper, PlayerManager pm) : base(blooper)
		{
			this.pm = pm;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00008D70 File Offset: 0x00006F70
		public override void Enter()
		{
			base.Enter();
			this.blooper.QuickTurn(this.pm);
			this.blooper.PlayAnimation("popout", 24f, 6, delegate()
			{
				this.blooper.SpookReaction(this.pm);
			});
		}

		// Token: 0x0400009D RID: 157
		private PlayerManager pm;
	}
}
