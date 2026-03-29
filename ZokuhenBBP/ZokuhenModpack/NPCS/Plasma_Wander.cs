using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200000F RID: 15
	public class Plasma_Wander : Plasma_StateBase
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00005253 File Offset: 0x00003453
		public Plasma_Wander(Plasma plasma) : base(plasma)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005260 File Offset: 0x00003460
		public override void Enter()
		{
			base.Enter();
			this.npc.Navigator.SetSpeed(22f);
			this.npc.Navigator.maxSpeed = 22f;
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.npc, 0));
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000052B3 File Offset: 0x000034B3
		public override void Update()
		{
			base.Update();
		}
	}
}
