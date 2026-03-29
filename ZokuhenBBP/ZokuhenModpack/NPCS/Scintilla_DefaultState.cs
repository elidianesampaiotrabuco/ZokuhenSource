using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000017 RID: 23
	public class Scintilla_DefaultState : Scintilla_StateBase
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00005BF0 File Offset: 0x00003DF0
		public Scintilla_DefaultState(Scintilla scintilla) : base(scintilla)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005C08 File Offset: 0x00003E08
		private Vector3 newDestination()
		{
			IntVector2 gridPosition = IntVector2.GetGridPosition(this.npc.transform.position);
			Cell cell = this.npc.ec.CellFromPosition(gridPosition);
			Vector3 floorWorldPosition;
			if (cell.AllOpenNavDirections.Count > 0)
			{
				Direction direction = cell.AllOpenNavDirections[new Random().Next(cell.AllOpenNavDirections.Count)];
				IntVector2 intVector;
				this.npc.ec.FurthestTileInDir(gridPosition, direction, ref intVector);
				floorWorldPosition = this.npc.ec.CellFromPosition(intVector).FloorWorldPosition;
			}
			else
			{
				floorWorldPosition = this.npc.ec.CellFromPosition(gridPosition).FloorWorldPosition;
			}
			return floorWorldPosition;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005CC2 File Offset: 0x00003EC2
		public override void Enter()
		{
			base.Enter();
			this.targetState = new NavigationState_TargetPosition(this.npc, 256, this.npc.transform.position);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005CF4 File Offset: 0x00003EF4
		public override void Update()
		{
			if (this.nextTarget != Vector3.zero)
			{
				this.TargetPosition(this.nextTarget);
			}
			if (!this.npc.Navigator.HasDestination && this.npc.Navigator.Speed <= this.scintilla.topSpeed + 1f)
			{
				base.ChangeNavigationState(new NavigationState_TargetPosition(this.npc, 256, this.newDestination()));
			}
			if (this.npc.Navigator.NextPoint != this.npc.transform.position)
			{
				this._angleDiff = Mathf.DeltaAngle(this.npc.transform.eulerAngles.y, Mathf.Atan2(this.npc.Navigator.NextPoint.x - this.npc.transform.position.x, this.npc.Navigator.NextPoint.z - this.npc.transform.position.z) * 57.29578f);
			}
			else
			{
				this._angleDiff = 0f;
			}
			if (Mathf.Abs(this._angleDiff) > this.scintilla.angleRange)
			{
				this.npc.Navigator.maxSpeed = 0.1f;
				this.npc.Navigator.SetSpeed(0.1f);
			}
			else
			{
				this.npc.Navigator.maxSpeed = this.scintilla.topSpeed;
			}
			if (Mathf.Abs(this._angleDiff) <= this.scintilla.angleRange)
			{
				this._rotation = this.npc.transform.eulerAngles;
				this._rotation.y = this._rotation.y + Mathf.Min(this.scintilla.turnSpeed * Time.deltaTime * this.npc.TimeScale, Mathf.Abs(this._angleDiff)) * Mathf.Sign(this._angleDiff);
				this.npc.transform.eulerAngles = this._rotation;
			}
			base.Update();
			this.calloutTime -= Time.deltaTime * this.npc.TimeScale;
			if (this.calloutTime <= 0f)
			{
				this.calloutTime = 3f;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005F90 File Offset: 0x00004190
		public void TargetPosition(Vector3 target)
		{
			if (this.npc.Navigator.Speed > this.scintilla.topSpeed + 1f)
			{
				this.nextTarget = target;
			}
			else
			{
				base.ChangeNavigationState(this.targetState);
				this.targetState.UpdatePosition(target);
				this.npc.Navigator.SkipCurrentDestinationPoint();
				this.nextTarget = Vector3.zero;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00006008 File Offset: 0x00004208
		public override void DestinationEmpty()
		{
			if (!this.npc.Navigator.Wandering)
			{
				this.npc.Navigator.maxSpeed = 0.1f;
				this.npc.Navigator.SetSpeed(0.1f);
			}
			base.DestinationEmpty();
			this.currentStandardTargetPos.x = 0;
			this.currentStandardTargetPos.z = 0;
			if (this.npc.Navigator.Speed <= this.scintilla.topSpeed + 1f)
			{
				base.ChangeNavigationState(new NavigationState_TargetPosition(this.npc, 256, this.newDestination()));
			}
		}

		// Token: 0x0400003D RID: 61
		private NavigationState targetState;

		// Token: 0x0400003E RID: 62
		private Vector3 _rotation;

		// Token: 0x0400003F RID: 63
		private Vector3 nextTarget;

		// Token: 0x04000040 RID: 64
		private IntVector2 currentStandardTargetPos;

		// Token: 0x04000041 RID: 65
		private float _angleDiff;

		// Token: 0x04000042 RID: 66
		private float calloutTime = 3f;
	}
}
