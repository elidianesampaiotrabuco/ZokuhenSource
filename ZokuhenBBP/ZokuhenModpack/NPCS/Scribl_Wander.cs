using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000046 RID: 70
	public class Scribl_Wander : Scribl_StateBase
	{
		// Token: 0x0600010E RID: 270 RVA: 0x00009436 File Offset: 0x00007636
		public Scribl_Wander(Scribl scribl) : base(scribl)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00009448 File Offset: 0x00007648
		public override void Enter()
		{
			base.Enter();
			this.scribl.loopAnim = true;
			this.scribl.PlayAnimation("idle", 12f, 8, delegate()
			{
			});
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.npc, 256));
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000094B8 File Offset: 0x000076B8
		public override void OnStateTriggerEnter(Collider other)
		{
			base.OnStateTriggerEnter(other);
			if (other.tag.Contains("NPC") || other.tag.Contains("Player"))
			{
				this.npc.behaviorStateMachine.ChangeState(new Scribl_Knocked(this.scribl, other.GetComponent<Entity>()));
			}
		}
	}
}
