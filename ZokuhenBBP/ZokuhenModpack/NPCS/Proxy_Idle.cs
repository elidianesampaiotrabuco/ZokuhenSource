using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000062 RID: 98
	public class Proxy_Idle : Proxy_StateBase
	{
		// Token: 0x06000179 RID: 377 RVA: 0x0000B0EA File Offset: 0x000092EA
		public Proxy_Idle(Proxy proxy) : base(proxy)
		{
			base.ChangeNavigationState(new NavigationState_DoNothing(proxy, 893457));
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000B113 File Offset: 0x00009313
		public override void Enter()
		{
			this.timeLeft = (float)new Random().Next(30);
			base.Enter();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000B130 File Offset: 0x00009330
		public override void Update()
		{
			base.Update();
			this.timeLeft -= Time.deltaTime * this.proxy.TimeScale;
			if (this.timeLeft <= 0f)
			{
				this.proxy.behaviorStateMachine.ChangeState(new Proxy_Wander(this.proxy));
			}
		}

		// Token: 0x040000E1 RID: 225
		private float timeLeft = 30f;
	}
}
