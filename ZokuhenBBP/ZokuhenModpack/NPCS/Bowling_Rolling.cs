using System;
using Gemu.Animation;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200000C RID: 12
	public class Bowling_Rolling : Bowling_StateBase
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00004A24 File Offset: 0x00002C24
		public Bowling_Rolling(BowlingNPC terrence) : base(terrence)
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004A38 File Offset: 0x00002C38
		private Vector3 newDestination()
		{
			IntVector2 gridPosition = IntVector2.GetGridPosition(this.npc.transform.position);
			Cell cell = this.npc.ec.CellFromPosition(gridPosition);
			Direction direction = cell.AllOpenNavDirections[new Random().Next(cell.AllOpenNavDirections.Count)];
			IntVector2 intVector;
			this.npc.ec.FurthestTileInDir(gridPosition, direction, ref intVector);
			return this.npc.ec.CellFromPosition(intVector).FloorWorldPosition;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004AC0 File Offset: 0x00002CC0
		public override void Enter()
		{
			base.Enter();
			this.terrence.PlayAudio("Scream");
			this.npc.Navigator.SetSpeed(35f);
			this.npc.Navigator.maxSpeed = 35f;
			this.npc.navigationStateMachine.ChangeState(new NavigationState_TargetPosition(this.npc, 128, this.newDestination()));
			this.terrence.StartAnimation(new GAnimation_Looped("roll", this.terrence, 12f, 8));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004B5C File Offset: 0x00002D5C
		public override void DestinationEmpty()
		{
			this.rollsLeft--;
			Debug.Log("Spot hit");
			if (this.rollsLeft <= 0)
			{
				this.terrence.ResetAnimaton("idle");
				this.npc.behaviorStateMachine.ChangeState(new Bowling_Idle(this.terrence));
			}
			base.DestinationEmpty();
			if (this.rollsLeft > 0)
			{
				this.terrence.PlayAudio("Bonk");
				this.npc.navigationStateMachine.ChangeState(new NavigationState_TargetPosition(this.npc, 128, this.newDestination()));
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004C10 File Offset: 0x00002E10
		public override void OnStateTriggerEnter(Collider other)
		{
			base.OnStateTriggerEnter(other);
			if (other.GetComponent<Entity>() != null)
			{
				Entity component = other.GetComponent<Entity>();
				if (!component.Squished)
				{
					component.Squish(10f);
					this.terrence.PlayAudio("Knock");
				}
			}
		}

		// Token: 0x0400001D RID: 29
		private int rollsLeft = 4;
	}
}
