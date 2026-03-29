using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200002F RID: 47
	public class SurveyGuy : CustomNPC, IEntityTrigger
	{
		// Token: 0x060000CB RID: 203 RVA: 0x0000833A File Offset: 0x0000653A
		public override void Initialize()
		{
			base.Initialize();
			this.behaviorStateMachine.ChangeState(new SurveyGuy_Wander(this));
		}
	}
}
