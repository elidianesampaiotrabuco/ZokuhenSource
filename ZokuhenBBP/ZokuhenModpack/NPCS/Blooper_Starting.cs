using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200003B RID: 59
	public class Blooper_Starting : Blooper_StateBase
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00008C2F File Offset: 0x00006E2F
		public Blooper_Starting(Blooper blooper) : base(blooper)
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00008C3C File Offset: 0x00006E3C
		public override void Enter()
		{
			base.Enter();
			this.npc.Navigator.SetSpeed(60f);
			this.npc.Navigator.maxSpeed = 60f;
			this.npc.behaviorStateMachine.ChangeNavigationState(new NavigationState_TargetPosition(this.npc, 6498, this.blooper.getNewPosition, true));
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00008CA9 File Offset: 0x00006EA9
		public override void DestinationEmpty()
		{
			this.npc.behaviorStateMachine.ChangeState(new Blooper_Awaiting(this.blooper));
			base.DestinationEmpty();
		}
	}
}
