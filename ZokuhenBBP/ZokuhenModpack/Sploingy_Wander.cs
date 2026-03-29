using System;

namespace ZokuhenModpack
{
	// Token: 0x0200001A RID: 26
	public class Sploingy_Wander : Sploingy_StateBase
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00006337 File Offset: 0x00004537
		public Sploingy_Wander(Sploingy sploingy) : base(sploingy)
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00006344 File Offset: 0x00004544
		public override void Enter()
		{
			this.npc.Navigator.SetSpeed(24f);
			this.npc.Navigator.maxSpeed = 24f;
			this.sploingy.navigationStateMachine.ChangeState(new NavigationState_WanderRandom(this.sploingy, 74));
		}
	}
}
