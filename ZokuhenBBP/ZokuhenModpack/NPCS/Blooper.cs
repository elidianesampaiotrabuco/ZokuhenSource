using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000039 RID: 57
	public class Blooper : CustomNPC, IEntityTrigger
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x000088CA File Offset: 0x00006ACA
		public void SetupPrefab()
		{
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000088D0 File Offset: 0x00006AD0
		public override void Initialize()
		{
			base.Initialize();
			this.goofBall = new List<Cell>();
			this.goofBall.AddRange(this.ec.mainHall.GetTilesOfShape(8, false));
			this.goofBall.AddRange(this.ec.mainHall.GetTilesOfShape(2, false));
			this.navigator.SetRoomAvoidance(true);
			this.behaviorStateMachine.ChangeState(new Blooper_Starting(this));
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000894C File Offset: 0x00006B4C
		public Vector3 getNewPosition
		{
			get
			{
				return this.goofBall[Random.Range(0, this.goofBall.Count)].CenterWorldPosition;
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000897F File Offset: 0x00006B7F
		public void SpookReaction(PlayerManager player)
		{
			this.ec.MakeNoise(base.transform.position, 6);
			base.PlayAudio("Spook");
			base.Invoke("Retract", 3f);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00008B84 File Offset: 0x00006D84
		private IEnumerator TurnPlayer(PlayerManager player, float speed)
		{
			float time = 0.5f;
			Vector3 vector = default(Vector3);
			player.plm.am.moveMods.Add(this.moveMod);
			while (time > 0f)
			{
				vector = Vector3.RotateTowards(Vector3Extensions.ZeroOutY(player.transform.forward), (Vector3Extensions.ZeroOutY(base.transform.position) - Vector3Extensions.ZeroOutY(player.transform.position)).normalized, Time.deltaTime * 2f * 3.1415927f * speed, 0f);
				player.transform.rotation = Quaternion.LookRotation(vector, Vector3.up);
				time -= Time.deltaTime;
				yield return null;
			}
			player.plm.am.moveMods.Remove(this.moveMod);
			yield break;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00008BC7 File Offset: 0x00006DC7
		private void Retract()
		{
			base.PlayAnimation("retreat", 24f, 6, delegate()
			{
				this.behaviorStateMachine.ChangeState(new Blooper_Starting(this));
			});
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008BE8 File Offset: 0x00006DE8
		public void QuickTurn(PlayerManager player)
		{
			base.StartCoroutine(this.TurnPlayer(player, 2f));
		}

		// Token: 0x0400009A RID: 154
		private MovementModifier moveMod = new MovementModifier(Vector3.zero, 0f);

		// Token: 0x0400009B RID: 155
		private List<Cell> goofBall;
	}
}
