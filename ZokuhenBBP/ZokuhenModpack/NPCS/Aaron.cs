using System;
using MTM101BaldAPI.Reflection;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000010 RID: 16
	public class Aaron : NPC, IEntityTrigger
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000052C0 File Offset: 0x000034C0
		public AudioManager AudioManager
		{
			get
			{
				return this.audioManager;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000052D8 File Offset: 0x000034D8
		public override void Initialize()
		{
			base.Initialize();
			this.Buildhotspot();
			this.audioManager = base.GetComponent<PropagatedAudioManager>();
			this.navigator.SetRoomAvoidance(true);
			GemuExtensions.SetSuboveride(this.audioManager, true);
			GemuExtensions.SetSubcolor(this.audioManager, GemuExtensions.from255(default(Color), 255f, 128f, 0f));
			this.spriteRenderer[0].gameObject.AddComponent<SpriteRotator>();
			this.rotator = this.spriteRenderer[0].GetComponent<SpriteRotator>();
			ReflectionHelpers.ReflectionSetVariable(this.rotator, "sprites", this.sprites);
			ReflectionHelpers.ReflectionSetVariable(this.rotator, "spriteRenderer", this.spriteRenderer[0]);
			this.behaviorStateMachine.ChangeState(new Aaron_Wander(this));
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000053AC File Offset: 0x000035AC
		private void Buildhotspot()
		{
			GameObject gameObject = new GameObject("Hotspot");
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.transform.position = base.gameObject.transform.position;
			SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
			sphereCollider.radius = 4f;
			sphereCollider.isTrigger = true;
			Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
			rigidbody.constraints = 126;
			rigidbody.useGravity = false;
			AaronItemHotspot aaronItemHotspot = gameObject.AddComponent<AaronItemHotspot>();
			aaronItemHotspot.aaron = this;
			gameObject.SetActive(true);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005444 File Offset: 0x00003644
		protected override void VirtualUpdate()
		{
			base.VirtualUpdate();
			this.clock -= base.TimeScale * Time.deltaTime;
			if (this.clock <= 0f)
			{
				if (Random.Range(0, 6) == 1)
				{
					this.audioManager.PlayRandomAudio(this.idleAudio);
				}
				this.clock = 3f;
			}
		}

		// Token: 0x04000028 RID: 40
		private AudioManager audioManager;

		// Token: 0x04000029 RID: 41
		public SoundObject[] idleAudio;

		// Token: 0x0400002A RID: 42
		public SoundObject[] donatedAudio;

		// Token: 0x0400002B RID: 43
		public SpriteRotator rotator;

		// Token: 0x0400002C RID: 44
		public Sprite[] sprites;

		// Token: 0x0400002D RID: 45
		public WeightedItemObject[] lootTable;

		// Token: 0x0400002E RID: 46
		private float clock = 3f;
	}
}
