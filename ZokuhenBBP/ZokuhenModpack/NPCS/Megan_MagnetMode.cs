using System;
using Gemu.Animation;
using MTM101BaldAPI;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200001F RID: 31
	public class Megan_MagnetMode : Megan_StateBase
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00006BB6 File Offset: 0x00004DB6
		public Megan_MagnetMode(Megan megan) : base(megan)
		{
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00006BD8 File Offset: 0x00004DD8
		public override void Enter()
		{
			base.Enter();
			this.megan.PlayAudio("Shazam");
			this.megan.StartAnimation(new GAnimation_Looped("magnet", this.megan, 12f, 3));
			this.targetTime = Random.Range(25f, 45f);
			this.npc.navigationStateMachine.ChangeState(new NavigationState_DoNothing(this.npc, 74));
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00006C53 File Offset: 0x00004E53
		public override void Exit()
		{
			this.megan.ClearMoveMods();
			this.megan.loopAnim = false;
			base.Exit();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00006C78 File Offset: 0x00004E78
		public override void Update()
		{
			base.Update();
			this.megan.MagnetMode();
			this.elapsedTime += Time.deltaTime * this.npc.ec.NpcTimeScale;
			if (this.elapsedTime >= this.targetTime)
			{
				DebugMenu.LogEvent("Its not time");
				this.megan.PlayAudio("End");
				this.megan.ResetAnimaton("idle");
				this.npc.behaviorStateMachine.ChangeState(new Megan_Wandering(this.megan));
				this.elapsedTime = 0f;
			}
			foreach (PlayerManager playerManager in Object.FindObjectsOfType<PlayerManager>())
			{
				if ((Vector3Extensions.ZeroOutY(playerManager.transform.position) - Vector3Extensions.ZeroOutY(this.megan.transform.position)).magnitude <= 2f)
				{
					if (playerManager.itm.Has(EnumExtensions.GetFromExtendedName<Items>("Chip")))
					{
						playerManager.itm.Remove(EnumExtensions.GetFromExtendedName<Items>("Chip"));
						this.npc.behaviorStateMachine.ChangeState(new Megan_Chip(this.megan));
						break;
					}
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006DDC File Offset: 0x00004FDC
		public override void OnStateTriggerEnter(Collider other)
		{
			if (other.isTrigger && other.GetComponent<Entity>() != null)
			{
				this.megan.PlayRandomAudio("Catch", 3);
			}
		}

		// Token: 0x0400005A RID: 90
		private float elapsedTime = 0f;

		// Token: 0x0400005B RID: 91
		private float targetTime = 30f;
	}
}
