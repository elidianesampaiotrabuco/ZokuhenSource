using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000048 RID: 72
	public class Scribl_Mad : Scribl_StateBase
	{
		// Token: 0x06000114 RID: 276 RVA: 0x000095B3 File Offset: 0x000077B3
		public Scribl_Mad(Scribl scribl) : base(scribl)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000095C0 File Offset: 0x000077C0
		public override void Enter()
		{
			base.Enter();
			this.scribl.UpdateSprite("mad");
			this.scribl.Navigator.SetSpeed(30f);
			base.ChangeNavigationState(new NavigationState_TargetPosition(this.npc, 256, this.scribl.targetEntity.transform.position, true));
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00009629 File Offset: 0x00007829
		public override void Update()
		{
			this.currentNavigationState.UpdatePosition(this.scribl.targetEntity.transform.position);
			base.Update();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00009654 File Offset: 0x00007854
		public override void OnStateTriggerEnter(Collider other)
		{
			base.OnStateTriggerEnter(other);
			if (other.tag.Contains("NPC") || other.tag.Contains("Player"))
			{
				if (other.GetComponent<Entity>() != this.scribl.targetEntity)
				{
					this.scribl.PlayAudio("MoveIt");
					this.scribl.PlayAudio("Scratch");
					other.GetComponent<Entity>().AddForce(new Force(other.transform.position - this.scribl.transform.position, 10f, -10f));
				}
				else
				{
					this.scribl.PlayAudio("Scratch");
					this.scribl.targetEntity.AddForce(new Force(other.transform.position - this.scribl.transform.position, 20f, -10f));
					this.scribl.Navigator.SetSpeed(20f);
					this.scribl.behaviorStateMachine.ChangeState(new Scribl_Wander(this.scribl));
				}
			}
		}
	}
}
