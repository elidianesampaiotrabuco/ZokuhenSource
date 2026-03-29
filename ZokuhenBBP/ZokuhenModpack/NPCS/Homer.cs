using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000065 RID: 101
	public class Homer : CustomNPC, IEntityTrigger
	{
		// Token: 0x06000183 RID: 387 RVA: 0x0000B288 File Offset: 0x00009488
		public override void Initialize()
		{
			base.Initialize();
			this.behaviorStateMachine.ChangeState(new Homer_Idle(this));
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000B2A4 File Offset: 0x000094A4
		public void ShootGrapple()
		{
			HomerGrapple homerGrapple = Object.Instantiate<HomerGrapple>(this.hookPre, base.transform.position, base.transform.rotation);
			homerGrapple.Fire(this.ec);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000B2E1 File Offset: 0x000094E1
		public void OnCatch()
		{
			this.behaviorStateMachine.ChangeState(new Homer_PostCatch(this));
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000B2F6 File Offset: 0x000094F6
		public void OnHitWall()
		{
			this.behaviorStateMachine.ChangeState(new Homer_Idle(this));
		}

		// Token: 0x040000E3 RID: 227
		public HomerGrapple hookPre;
	}
}
