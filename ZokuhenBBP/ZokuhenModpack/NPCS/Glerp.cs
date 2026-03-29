using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200005D RID: 93
	public class Glerp : CustomNPC, IEntityTrigger
	{
		// Token: 0x0600016B RID: 363 RVA: 0x0000AEED File Offset: 0x000090ED
		public void SetupPrefab()
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000AEF0 File Offset: 0x000090F0
		public override void Initialize()
		{
			base.Initialize();
			this.behaviorStateMachine.ChangeState(new Glerp_Floating(this));
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000AF0C File Offset: 0x0000910C
		protected override void VirtualUpdate()
		{
			base.VirtualUpdate();
			this.t -= this.spriteSpeed * Time.deltaTime * this.ec.EnvironmentTimeScale;
			SpriteRendererExtensionMethod.SetSpriteRotation(this.spriteRenderer[0], this.t);
		}

		// Token: 0x040000DC RID: 220
		private float t = 0f;

		// Token: 0x040000DD RID: 221
		private float spriteSpeed = 45f;
	}
}
