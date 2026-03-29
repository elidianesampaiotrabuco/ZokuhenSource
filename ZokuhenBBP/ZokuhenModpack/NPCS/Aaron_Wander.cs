using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000012 RID: 18
	public class Aaron_Wander : Aaron_StateBase
	{
		// Token: 0x06000046 RID: 70 RVA: 0x000054DC File Offset: 0x000036DC
		public Aaron_Wander(Aaron aaron) : base(aaron)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005509 File Offset: 0x00003709
		public override void Enter()
		{
			base.Enter();
			base.ChangeNavigationState(new NavigationState_WanderRandom(this.npc, 0));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005528 File Offset: 0x00003728
		public override void Update()
		{
			base.Update();
			if (this.npc.Navigator.HasDestination)
			{
				float num = Mathf.DeltaAngle(this.npc.transform.eulerAngles.y, Mathf.Atan2(this.npc.Navigator.NextPoint.x - this.npc.transform.position.x, this.npc.Navigator.NextPoint.z - this.npc.transform.position.z) * 57.29578f);
				if (num >= 0f - this.angleRange && num <= 0f + this.angleRange)
				{
					this.npc.Navigator.SetSpeed(this.wanderSpeed);
				}
				else
				{
					this.npc.Navigator.SetSpeed(0f);
					this.npc.Navigator.maxSpeed = 0f;
				}
				this.npc.transform.Rotate(new Vector3(0f, this.turnSpeed * Mathf.Sign(num) * Time.deltaTime, 0f));
			}
		}

		// Token: 0x04000030 RID: 48
		private float wanderSpeed = 10f;

		// Token: 0x04000031 RID: 49
		private float angleRange = 5f;

		// Token: 0x04000032 RID: 50
		private float turnSpeed = 22.5f;
	}
}
