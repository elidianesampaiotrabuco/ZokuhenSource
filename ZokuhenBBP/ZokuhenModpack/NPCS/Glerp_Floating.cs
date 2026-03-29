using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200005F RID: 95
	public class Glerp_Floating : Glerp_StateBase
	{
		// Token: 0x06000170 RID: 368 RVA: 0x0000AF8C File Offset: 0x0000918C
		public Glerp_Floating(Glerp glerp) : base(glerp)
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000AF98 File Offset: 0x00009198
		public override void Enter()
		{
			base.Enter();
			this.npc.Navigator.SetSpeed(24f);
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.npc, 874278));
		}
	}
}
