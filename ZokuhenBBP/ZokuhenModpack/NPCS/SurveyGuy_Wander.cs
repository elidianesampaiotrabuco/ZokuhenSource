using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000031 RID: 49
	public class SurveyGuy_Wander : SurveyGuy_StateBase
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00008371 File Offset: 0x00006571
		public SurveyGuy_Wander(SurveyGuy surveyGuy) : base(surveyGuy)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00008380 File Offset: 0x00006580
		public override void Enter()
		{
			base.Enter();
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.surveyGuy, 893224));
			this.npc.Navigator.SetSpeed(20f);
			this.npc.Navigator.maxSpeed = 20f;
		}
	}
}
