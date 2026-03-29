using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000067 RID: 103
	public class Homer_Idle : Homer_StateBase
	{
		// Token: 0x06000189 RID: 393 RVA: 0x0000B326 File Offset: 0x00009526
		public Homer_Idle(Homer homer) : base(homer)
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000B340 File Offset: 0x00009540
		public override void Enter()
		{
			this.npc.Navigator.SetSpeed(16f);
			this.npc.Navigator.maxSpeed = 16f;
			this.timeUntilPrep = (float)new Random().Next(15, 30);
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.homer, 323));
		}

		// Token: 0x040000E5 RID: 229
		private float timeUntilPrep = 15f;
	}
}
