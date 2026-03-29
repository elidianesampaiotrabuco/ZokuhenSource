using System;
using System.Collections;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200004C RID: 76
	public class Forgotten : CustomNPC, IEntityTrigger
	{
		// Token: 0x0600011E RID: 286 RVA: 0x000097C8 File Offset: 0x000079C8
		public void SetupPrefab()
		{
			this.secondaryAudman = new GameObject("Secondary Audio Device").CreatePropagatedAudioManager(250f, 1500f);
			this.secondaryAudman.gameObject.transform.SetParent(base.transform);
			this.secondaryAudman.gameObject.transform.position = base.transform.position;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00009834 File Offset: 0x00007A34
		public override void Initialize()
		{
			base.Initialize();
			this.navigator.accel = 5f;
			this.navigator.SetSpeed(0f);
			this.behaviorStateMachine.ChangeState(new Forgotten_Sleepy(this));
			base.StartCoroutine(this.aggressionTimer());
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00009AF4 File Offset: 0x00007CF4
		public IEnumerator aggressionTimer()
		{
			while (this.Aggression < 3500)
			{
				this.Aggression += Mathf.RoundToInt(Random.Range(1f, 3f) + (float)this.playerLooking + (float)this.playerIsClose * Time.deltaTime * base.TimeScale);
				if (this.Aggression > 1200 && this.Aggression < 1222)
				{
					base.UpdateSprite("waking");
				}
				if (this.Aggression > 1600 && this.Aggression < 1622)
				{
					base.UpdateSprite("idle");
					if (!this.secondaryAudman.AnyAudioIsPlaying)
					{
						this.secondaryAudman.PlaySingle(this.audioBank.GetSound("Bell"));
					}
				}
				yield return new WaitForEndOfFrame();
			}
			base.UpdateSprite("freaky");
			this.secondaryAudman.PlaySingle(this.audioBank.GetSound("Roar"));
			this.audMan.QueueAudio(this.audioBank.GetSound("Freak"));
			this.audMan.SetLoop(true);
			this.behaviorStateMachine.ChangeState(new Forgotten_Charging(this));
			yield break;
		}

		// Token: 0x040000AC RID: 172
		public int Aggression = 0;

		// Token: 0x040000AD RID: 173
		public int playerLooking = 0;

		// Token: 0x040000AE RID: 174
		public int playerIsClose = 0;

		// Token: 0x040000AF RID: 175
		public AudioManager secondaryAudman;
	}
}
