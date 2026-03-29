using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000040 RID: 64
	public class NachoMan_Wander : NachoMan_StateBase
	{
		// Token: 0x060000FB RID: 251 RVA: 0x00009220 File Offset: 0x00007420
		public NachoMan_Wander(NachoMan nachoMan) : base(nachoMan)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000922C File Offset: 0x0000742C
		public override void Enter()
		{
			base.Enter();
			this.nachoMan.hotspots.SetActive(false);
			this.nachoMan.UpdateSprite("idle");
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.npc, 256));
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000927C File Offset: 0x0000747C
		public override void OnStateTriggerEnter(Collider other)
		{
			base.OnStateTriggerEnter(other);
			if (other.tag == "Player")
			{
				this.nachoMan.behaviorStateMachine.ChangeState(new NachoMan_Choose(this.nachoMan, other.GetComponent<PlayerManager>()));
			}
		}
	}
}
