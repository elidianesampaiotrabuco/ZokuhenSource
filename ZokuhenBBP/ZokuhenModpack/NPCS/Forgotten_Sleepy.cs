using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200004E RID: 78
	public class Forgotten_Sleepy : Forgotten_StateBase
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00009B45 File Offset: 0x00007D45
		public Forgotten_Sleepy(Forgotten forgotten) : base(forgotten)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00009B51 File Offset: 0x00007D51
		public override void Enter()
		{
			base.Enter();
			this.npc.behaviorStateMachine.ChangeNavigationState(new NavigationState_DoNothing(this.npc, 999));
			this.forgotten.UpdateSprite("sleep");
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00009B8D File Offset: 0x00007D8D
		public override void InPlayerSight(PlayerManager player)
		{
			base.InPlayerSight(player);
			this.forgotten.playerLooking = 1;
		}
	}
}
