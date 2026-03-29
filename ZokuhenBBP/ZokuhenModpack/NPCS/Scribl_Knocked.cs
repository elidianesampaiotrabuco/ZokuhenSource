using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000047 RID: 71
	public class Scribl_Knocked : Scribl_StateBase
	{
		// Token: 0x06000112 RID: 274 RVA: 0x0000951F File Offset: 0x0000771F
		public Scribl_Knocked(Scribl scribl, Entity spoofy) : base(scribl)
		{
			this.storg = spoofy;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00009534 File Offset: 0x00007734
		public override void Enter()
		{
			base.Enter();
			this.scribl.loopAnim = false;
			this.scribl.GetComponent<Entity>().AddForce(new Force(-this.scribl.transform.forward, 20f, -20f));
			base.ChangeNavigationState(new NavigationState_DoNothing(this.npc, 256));
			this.scribl.OnHit(this.storg);
		}

		// Token: 0x040000AA RID: 170
		private Entity storg;
	}
}
