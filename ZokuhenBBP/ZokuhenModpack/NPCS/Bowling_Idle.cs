using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200000B RID: 11
	public class Bowling_Idle : Bowling_StateBase
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00004925 File Offset: 0x00002B25
		public Bowling_Idle(BowlingNPC terrence) : base(terrence)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004931 File Offset: 0x00002B31
		public override void Enter()
		{
			base.Enter();
			this.terrence.UpdateSprite("idle");
			this.npc.navigationStateMachine.ChangeState(new NavigationState_DoNothing(this.npc, 128));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004970 File Offset: 0x00002B70
		public override void PlayerInSight(PlayerManager player)
		{
			base.PlayerInSight(player);
			if (Vector3.Distance(player.transform.position, this.npc.transform.position) <= 30f)
			{
				this.npc.behaviorStateMachine.ChangeState(new Bowling_Rolling(this.terrence));
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000049D0 File Offset: 0x00002BD0
		public override void Update()
		{
			base.Update();
			if (this.npc.GetComponent<Entity>().InternalMovement != Vector3.zero)
			{
				this.npc.behaviorStateMachine.ChangeState(new Bowling_Rolling(this.terrence));
			}
		}
	}
}
