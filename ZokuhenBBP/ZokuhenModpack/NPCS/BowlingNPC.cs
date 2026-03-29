using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000009 RID: 9
	public class BowlingNPC : CustomNPC, IEntityTrigger
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000048DF File Offset: 0x00002ADF
		public override void Initialize()
		{
			base.Initialize();
			this.behaviorStateMachine.ChangeState(new Bowling_Idle(this));
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000048FB File Offset: 0x00002AFB
		public void ForceReset()
		{
			base.ResetAnimaton("idle");
		}
	}
}
