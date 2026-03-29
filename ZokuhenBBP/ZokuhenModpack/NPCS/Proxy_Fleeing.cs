using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000064 RID: 100
	public class Proxy_Fleeing : Proxy_StateBase
	{
		// Token: 0x06000180 RID: 384 RVA: 0x0000B206 File Offset: 0x00009406
		public Proxy_Fleeing(Proxy proxy, PlayerManager pm) : base(proxy)
		{
			this.pm = pm;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000B21C File Offset: 0x0000941C
		public override void Enter()
		{
			base.Enter();
			this.proxy.Navigator.SetSpeed(60f);
			base.ChangeNavigationState(new NavigationState_WanderFlee(this.proxy, 893457, this.pm.DijkstraMap));
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000B269 File Offset: 0x00009469
		public override void DestinationEmpty()
		{
			this.proxy.behaviorStateMachine.ChangeState(new Proxy_Wander(this.proxy));
		}

		// Token: 0x040000E2 RID: 226
		private PlayerManager pm;
	}
}
