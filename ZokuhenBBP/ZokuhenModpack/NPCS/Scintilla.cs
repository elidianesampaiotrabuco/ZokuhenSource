using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000014 RID: 20
	public class Scintilla : CustomNPC, IEntityTrigger
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00005752 File Offset: 0x00003952
		public void SetupPrefab()
		{
			this.Buildhotspot();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000575C File Offset: 0x0000395C
		private void Buildhotspot()
		{
			GameObject gameObject = new GameObject("Hotspot", new Type[]
			{
				typeof(SphereCollider),
				typeof(Rigidbody),
				typeof(ScintillaHotSpot)
			});
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.transform.position = base.gameObject.transform.position;
			SphereCollider component = gameObject.GetComponent<SphereCollider>();
			component.radius = 4f;
			component.isTrigger = true;
			Rigidbody component2 = gameObject.GetComponent<Rigidbody>();
			component2.constraints = 126;
			component2.useGravity = false;
			ScintillaHotSpot component3 = gameObject.GetComponent<ScintillaHotSpot>();
			component3.scintilla = this;
			gameObject.SetActive(true);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005825 File Offset: 0x00003A25
		public void NavigatorSetup()
		{
			base.Navigator.accel = 5f;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000583C File Offset: 0x00003A3C
		public override void Initialize()
		{
			base.Initialize();
			this.loopAnim = true;
			base.PlayAnimation("idle", 12f, 3, delegate()
			{
			});
			this.audMan.QueueAudio(this.audioBank.GetSound("Loop"));
			this.audMan.SetLoop(true);
			this.behaviorStateMachine.ChangeState(new Scintilla_DefaultState(this));
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000058C4 File Offset: 0x00003AC4
		protected override void VirtualUpdate()
		{
			base.VirtualUpdate();
		}

		// Token: 0x04000034 RID: 52
		public MovementModifier burn = new MovementModifier(Vector3.zero, 0.4f);

		// Token: 0x04000035 RID: 53
		public float topSpeed = 75f;

		// Token: 0x04000036 RID: 54
		public float turnSpeed = 12.5f;

		// Token: 0x04000037 RID: 55
		public float angleRange = 15f;
	}
}
