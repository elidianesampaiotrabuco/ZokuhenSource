using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200003C RID: 60
	public class Blooper_Awaiting : Blooper_StateBase
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00008CCF File Offset: 0x00006ECF
		public Blooper_Awaiting(Blooper blooper) : base(blooper)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00008CDB File Offset: 0x00006EDB
		public override void Enter()
		{
			base.Enter();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00008CE8 File Offset: 0x00006EE8
		public override void PlayerInSight(PlayerManager player)
		{
			base.PlayerInSight(player);
			if (Vector3.Distance(player.transform.position, this.npc.transform.position) <= 15f)
			{
				this.npc.behaviorStateMachine.ChangeState(new Blooper_Popout(this.blooper, player));
			}
		}
	}
}
