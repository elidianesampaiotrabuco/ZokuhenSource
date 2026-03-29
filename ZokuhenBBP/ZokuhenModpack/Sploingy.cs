using System;
using UnityEngine;

namespace ZokuhenModpack
{
	// Token: 0x02000018 RID: 24
	public class Sploingy : CustomNPC, IEntityTrigger
	{
		// Token: 0x06000065 RID: 101 RVA: 0x000060BC File Offset: 0x000042BC
		public void SetupPrefab()
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000060BF File Offset: 0x000042BF
		public override void Initialize()
		{
			base.Initialize();
			this.baseHeight = base.GetComponent<Entity>().BaseHeight;
			base.UpdateSprite("idle");
			this.behaviorStateMachine.ChangeState(new Sploingy_Wander(this));
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000060F8 File Offset: 0x000042F8
		protected override void VirtualUpdate()
		{
			base.VirtualUpdate();
			this.bingus += -Time.deltaTime * this.jumpySpeed;
			this.angleFunny += this.bingus * this.ec.NpcTimeScale * Time.deltaTime * this.jumpySpeed;
			if (this.angleFunny < 0f && this.bingus <= 0f)
			{
				this.angleFunny = 0f;
				this.bingus = 5f;
				base.PlayAudio("Boing");
			}
			base.GetComponent<Entity>().SetHeight(this.baseHeight + this.angleFunny / this.heightRange);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000061BC File Offset: 0x000043BC
		protected override void VirtualOnTriggerStay(Collider other)
		{
			base.VirtualOnTriggerStay(other);
			if (this.angleFunny < 1.5f && !this.pushingEntity)
			{
				if (other.CompareTag("NPC") || other.CompareTag("Player"))
				{
					Entity component = other.GetComponent<Entity>();
					Entity component2 = base.GetComponent<Entity>();
					if (component != null)
					{
						component.AddForce(new Force((component.transform.position + component2.transform.position).normalized, 40f, -15f));
						component2.AddForce(new Force(-component2.Velocity, 20f, -10f));
						this.pushingEntity = true;
						base.PlayAudio("Hit");
						base.PlayRandomAudio("Line", 4);
						base.UpdateSprite("push");
						base.Invoke("revertTheSprite", 1f);
					}
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000062D2 File Offset: 0x000044D2
		private void revertTheSprite()
		{
			this.pushingEntity = false;
			base.UpdateSprite("idle");
		}

		// Token: 0x04000043 RID: 67
		private float baseHeight;

		// Token: 0x04000044 RID: 68
		private float angleFunny = 0f;

		// Token: 0x04000045 RID: 69
		private float bingus = 0f;

		// Token: 0x04000046 RID: 70
		private float jumpySpeed = 5f;

		// Token: 0x04000047 RID: 71
		private float heightRange = 4f;

		// Token: 0x04000048 RID: 72
		private bool pushingEntity = false;
	}
}
