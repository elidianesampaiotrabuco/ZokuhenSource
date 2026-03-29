using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200001E RID: 30
	public class Megan_Wandering : Megan_StateBase
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00006A9A File Offset: 0x00004C9A
		public Megan_Wandering(Megan megan) : base(megan)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006ABC File Offset: 0x00004CBC
		public override void Enter()
		{
			base.Enter();
			this.megan.loopAnim = false;
			this.targetTime = Random.Range(25f, 45f);
			DebugMenu.LogEvent(this.targetTime);
			this.npc.Navigator.SetSpeed(20f);
			this.npc.navigationStateMachine.ChangeState(new NavigationState_WanderRandom(this.npc, 74));
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006B38 File Offset: 0x00004D38
		public override void Update()
		{
			base.Update();
			this.elapsedTime += Time.deltaTime * this.npc.ec.NpcTimeScale;
			if (this.elapsedTime >= this.targetTime)
			{
				DebugMenu.LogEvent("Its time");
				this.npc.behaviorStateMachine.ChangeState(new Megan_MagnetMode(this.megan));
				this.elapsedTime = 0f;
			}
		}

		// Token: 0x04000058 RID: 88
		private float elapsedTime = 0f;

		// Token: 0x04000059 RID: 89
		private float targetTime = 30f;
	}
}
