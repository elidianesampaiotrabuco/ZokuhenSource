using System;
using System.Collections;
using Gemu;
using MTM101BaldAPI.Reflection;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200000D RID: 13
	public class Plasma : NPC, IEntityTrigger
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00004C6C File Offset: 0x00002E6C
		public AudioManager AudioManager
		{
			get
			{
				return this.audioManager;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004C84 File Offset: 0x00002E84
		public void SetupPrefab()
		{
			this.spriteRenderer[0].gameObject.AddComponent<SpriteRotator>();
			this.rotator = this.spriteRenderer[0].GetComponent<SpriteRotator>();
			ReflectionHelpers.ReflectionSetVariable(this.rotator, "sprites", this.sprites);
			ReflectionHelpers.ReflectionSetVariable(this.rotator, "spriteRenderer", this.spriteRenderer[0]);
			this.audPew = ObjectFunctions.CreateSound("NPCs/pls_fire", EmptyClass.modInstance.mod.audioPath, new SoundMetadata(0, Color.red), "Pls_Spew", "wav", true);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004D20 File Offset: 0x00002F20
		public override void Initialize()
		{
			base.Initialize();
			this.audioManager = base.GetComponent<PropagatedAudioManager>();
			this.navigator.SetRoomAvoidance(true);
			GemuExtensions.SetSubcolor(this.audioManager, GemuExtensions.from255(default(Color), 255f, 64f, 0f));
			this.behaviorStateMachine.ChangeState(new Plasma_Wander(this));
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004D8C File Offset: 0x00002F8C
		protected override void VirtualUpdate()
		{
			base.VirtualUpdate();
			this.interval += Time.deltaTime * base.TimeScale * this.intervalMod;
			if (this.interval >= 2f)
			{
				int num = new Random().Next(8);
				if (num == 1)
				{
					base.StartCoroutine(this.Prepfire());
				}
				this.interval = 0f;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004FF8 File Offset: 0x000031F8
		private IEnumerator Prepfire()
		{
			this.interval = 0f;
			base.GetComponent<ActivityModifier>().moveMods.Add(this.freeze);
			this.intervalMod = 0f;
			yield return new WaitForSeconds(1f);
			this.audioManager.PlaySingle(this.audPew);
			Fireball fball = Object.Instantiate<Fireball>(this.fireball, base.transform.position, base.transform.rotation);
			fball.plasma = this;
			fball.Beep();
			base.GetComponent<Entity>().AddForce(new Force(-base.transform.forward, 10f, -10f));
			yield return new WaitForSeconds(1f);
			this.intervalMod = 1f;
			base.GetComponent<ActivityModifier>().moveMods.Remove(this.freeze);
			yield break;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00005018 File Offset: 0x00003218
		protected override void VirtualOnTriggerEnter(Collider other)
		{
			base.VirtualOnTriggerEnter(other);
			if (other.GetComponent<NPC>() != null)
			{
				this.BurnEntity(other.GetComponent<NPC>());
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005050 File Offset: 0x00003250
		public void BurnEntity(NPC npc)
		{
			ActivityModifier component = npc.GetComponent<ActivityModifier>();
			if (component != null)
			{
				if (!component.moveMods.Contains(this.moveMod))
				{
					GemuExtensions.Freeze(npc, this.moveMod, Color.black);
					this.OnBurnEntity(npc);
				}
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000050A6 File Offset: 0x000032A6
		public void OnBurnEntity(NPC npc)
		{
			base.StartCoroutine(this.burnTimer(npc));
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000051C4 File Offset: 0x000033C4
		private IEnumerator burnTimer(NPC npc)
		{
			yield return new WaitForSeconds(10f);
			ActivityModifier am = npc.GetComponent<ActivityModifier>();
			if (am != null)
			{
				if (am.moveMods.Contains(this.moveMod))
				{
					GemuExtensions.Unfreeze(npc, this.moveMod);
				}
			}
			yield break;
		}

		// Token: 0x0400001E RID: 30
		private AudioManager audioManager;

		// Token: 0x0400001F RID: 31
		public SpriteRotator rotator;

		// Token: 0x04000020 RID: 32
		public Sprite[] sprites;

		// Token: 0x04000021 RID: 33
		public MovementModifier moveMod = new MovementModifier(Vector3.zero, 0.1f);

		// Token: 0x04000022 RID: 34
		public Fireball fireball;

		// Token: 0x04000023 RID: 35
		public float interval = 0f;

		// Token: 0x04000024 RID: 36
		public SoundObject audPew;

		// Token: 0x04000025 RID: 37
		private float intervalMod = 1f;

		// Token: 0x04000026 RID: 38
		private MovementModifier freeze = new MovementModifier(Vector3.zero, 0f);
	}
}
