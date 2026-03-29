using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000044 RID: 68
	public class Scribl : CustomNPC, IEntityTrigger
	{
		// Token: 0x06000108 RID: 264 RVA: 0x000093AF File Offset: 0x000075AF
		public void SetupPrefab()
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000093B2 File Offset: 0x000075B2
		public override void Initialize()
		{
			base.Initialize();
			this.navigator.SetSpeed(20f);
			this.behaviorStateMachine.ChangeState(new Scribl_Wander(this));
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000093DF File Offset: 0x000075DF
		public void OnHit(Entity entity)
		{
			this.targetEntity = entity;
			base.Invoke("FuckYouBozo", 3f);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000093FA File Offset: 0x000075FA
		private void FuckYouBozo()
		{
			base.PlayAudio("WalkingHere");
			this.behaviorStateMachine.ChangeState(new Scribl_Mad(this));
		}

		// Token: 0x040000A7 RID: 167
		public Entity targetEntity;
	}
}
