using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000060 RID: 96
	public class Proxy : CustomNPC, IEntityTrigger
	{
		// Token: 0x06000172 RID: 370 RVA: 0x0000AFCF File Offset: 0x000091CF
		public void SetupPrefab()
		{
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000AFD2 File Offset: 0x000091D2
		public override void Initialize()
		{
			base.Initialize();
			this.behaviorStateMachine.ChangeState(new Proxy_Idle(this));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000AFF0 File Offset: 0x000091F0
		public void OnSee(PlayerManager player)
		{
			if (!this.seenFlag)
			{
				this.seenFlag = true;
				float num = Vector3.Distance(player.transform.position, base.transform.position);
				this.navigator.SetSpeed(0f);
				if (num > 20f)
				{
					if (num > 100f)
					{
						DebugMenu.LogEvent("Huh?");
					}
					else
					{
						DebugMenu.LogEvent("Oh my god!");
						this.behaviorStateMachine.ChangeState(new Proxy_Fleeing(this, player));
					}
				}
				else
				{
					DebugMenu.LogEvent("WHO IS THAT?!?!!?!??");
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000B099 File Offset: 0x00009299
		public void SetSeen(bool flag)
		{
			this.seenFlag = flag;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000B0A3 File Offset: 0x000092A3
		public void ResetSpeed()
		{
			this.navigator.SetSpeed(16f);
			this.navigator.maxSpeed = 16f;
		}

		// Token: 0x040000DF RID: 223
		private bool seenFlag = false;
	}
}
