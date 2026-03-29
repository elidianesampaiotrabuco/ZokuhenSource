using System;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000007 RID: 7
	public class MrCrate_Idle : MrCrate_StateBase
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00004838 File Offset: 0x00002A38
		public MrCrate_Idle(MrCrate mrCrate) : base(mrCrate)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004844 File Offset: 0x00002A44
		public override void Enter()
		{
			base.Enter();
			base.ChangeNavigationState(new NavigationState_DoNothing(this.npc, 999));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004865 File Offset: 0x00002A65
		public override void PlayerSighted(PlayerManager player)
		{
			base.PlayerSighted(player);
			this.mrCrate.audMan.FlushQueue(true);
			this.mrCrate.audMan.PlaySingle(this.mrCrate.audEncounter);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000489E File Offset: 0x00002A9E
		public override void PlayerLost(PlayerManager player)
		{
			base.PlayerLost(player);
			this.mrCrate.audMan.FlushQueue(true);
			this.mrCrate.audMan.PlayRandomAudio(this.mrCrate.audLeave);
		}
	}
}
