using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000030 RID: 48
	public class SurveyGuy_StateBase : NpcState
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000835E File Offset: 0x0000655E
		public SurveyGuy_StateBase(SurveyGuy surveyGuy) : base(surveyGuy)
		{
			this.surveyGuy = surveyGuy;
		}

		// Token: 0x04000089 RID: 137
		protected SurveyGuy surveyGuy;
	}
}
