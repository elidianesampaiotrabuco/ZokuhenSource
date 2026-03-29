using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200004F RID: 79
	public class Forgotten_Charging : Forgotten_StateBase
	{
		// Token: 0x06000126 RID: 294 RVA: 0x00009BA4 File Offset: 0x00007DA4
		public Forgotten_Charging(Forgotten forgotten) : base(forgotten)
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00009BB0 File Offset: 0x00007DB0
		public override void Enter()
		{
			base.Enter();
			this.npc.behaviorStateMachine.ChangeNavigationState(new NavigationState_WanderRandom(this.npc, 999));
			this.npc.Navigator.SetSpeed(75f);
		}
	}
}
