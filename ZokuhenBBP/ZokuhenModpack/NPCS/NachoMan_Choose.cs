using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000041 RID: 65
	public class NachoMan_Choose : NachoMan_StateBase
	{
		// Token: 0x060000FE RID: 254 RVA: 0x000092CD File Offset: 0x000074CD
		public NachoMan_Choose(NachoMan nachoMan, PlayerManager pm) : base(nachoMan)
		{
			this.player = pm;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000092E0 File Offset: 0x000074E0
		public override void Enter()
		{
			base.Enter();
			this.nachoMan.UpdateSprite("choose");
			this.nachoMan.hotspots.SetActive(true);
			base.ChangeNavigationState(new NavigationState_DoNothing(this.npc, 256, true));
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00009330 File Offset: 0x00007530
		public override void Update()
		{
			base.Update();
			this.nachoMan.transform.LookAt(this.player.transform.position);
		}

		// Token: 0x040000A4 RID: 164
		protected PlayerManager player;
	}
}
