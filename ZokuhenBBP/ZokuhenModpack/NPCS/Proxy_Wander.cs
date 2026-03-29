using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000063 RID: 99
	public class Proxy_Wander : Proxy_StateBase
	{
		// Token: 0x0600017C RID: 380 RVA: 0x0000B192 File Offset: 0x00009392
		public Proxy_Wander(Proxy proxy) : base(proxy)
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000B19E File Offset: 0x0000939E
		public override void Enter()
		{
			base.Enter();
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.proxy, 893457));
			this.proxy.ResetSpeed();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000B1CB File Offset: 0x000093CB
		public override void InPlayerSight(PlayerManager player)
		{
			base.InPlayerSight(player);
			this.proxy.OnSee(player);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000B1E3 File Offset: 0x000093E3
		public override void Unsighted()
		{
			base.Unsighted();
			this.proxy.SetSeen(false);
			this.proxy.ResetSpeed();
		}
	}
}
