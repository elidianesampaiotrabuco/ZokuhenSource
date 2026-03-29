using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000068 RID: 104
	public class Homer_Prep : Homer_StateBase
	{
		// Token: 0x0600018B RID: 395 RVA: 0x0000B3A5 File Offset: 0x000095A5
		public Homer_Prep(Homer homer) : base(homer)
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000B3C3 File Offset: 0x000095C3
		public override void Enter()
		{
			base.ChangeNavigationState(new NavigationState_DoNothing(this.homer, 3457));
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000B3E0 File Offset: 0x000095E0
		public override void Update()
		{
			base.Update();
			this.timeUntilFire -= Time.deltaTime * this.homer.TimeScale;
			if (this.timeUntilFire <= 0f && !this.postFire)
			{
				this.postFire = true;
				this.homer.ShootGrapple();
			}
		}

		// Token: 0x040000E6 RID: 230
		private float timeUntilFire = 3f;

		// Token: 0x040000E7 RID: 231
		private bool postFire = false;
	}
}
