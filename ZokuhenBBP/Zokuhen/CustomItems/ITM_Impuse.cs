using System;
using Gemu;
using UnityEngine;
using ZokuhenModpack;

namespace Zokuhen.CustomItems
{
	// Token: 0x0200005B RID: 91
	public class ITM_Impuse : Item, IEntityTrigger
	{
		// Token: 0x0600015D RID: 349 RVA: 0x0000AAAC File Offset: 0x00008CAC
		public void SetupPrefab(Entity entity)
		{
			this.entity = entity;
			this.audioManager = base.gameObject.CreatePropagatedAudioManager(25f, 250f);
			this.audExplode = ObjectFunctions.CreateSound("Item/Minimoob_Explode", EmptyClass.getAudioPath, new SoundMetadata(1, Color.white), "Moob_Explode", "wav", true);
			this.audThrow = ObjectFunctions.CreateSound("Item/Minimoob_Throw", EmptyClass.getAudioPath, new SoundMetadata(1, Color.white), "Moob_Launch", "wav", true);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000AB34 File Offset: 0x00008D34
		public override bool Use(PlayerManager pm)
		{
			this.Spawn(pm.ec, pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, this.throwSpeed);
			this.audioManager.PlaySingle(this.audThrow);
			return true;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000AB94 File Offset: 0x00008D94
		public void Spawn(EnvironmentController ec, Vector3 position, Vector3 forward, float throwSpeed)
		{
			this.ec = ec;
			base.transform.position = position;
			base.transform.forward = forward;
			this.direction = base.transform.forward;
			this.entity.Initialize(ec, base.transform.position);
			this.entity.SetActive(true);
			this.entity.Enable(true);
			this.entity.SetTrigger(true);
			this.height = this.startHeight;
			this.entity.OnEntityMoveInitialCollision += new Entity.OnEntityMoveCollisionFunction(this.OnEntityMoveCollision);
			this.force = new Force(this.direction, throwSpeed, -15f);
			this.entity.AddForce(this.force);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000AC64 File Offset: 0x00008E64
		private void Update()
		{
			this.height -= this.gravity * Time.deltaTime * this.ec.EnvironmentTimeScale;
			this.entity.UpdateInternalMovement(Vector3.zero);
			if (this.height <= this.endHeight)
			{
				this.EXPLDOE();
				this.height = this.endHeight;
			}
			this.entity.SetHeight(this.height);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000ACE1 File Offset: 0x00008EE1
		private void OnEntityMoveCollision(RaycastHit hit)
		{
			this.EXPLDOE();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000ACEC File Offset: 0x00008EEC
		public void EXPLDOE()
		{
			if (!this.exploded)
			{
				this.exploded = true;
				this.audioManager.PlaySingle(this.audExplode);
				foreach (Entity entity in Object.FindObjectsOfType<Entity>())
				{
					if (Vector3.Distance(Vector3Extensions.ZeroOutY(entity.transform.position), Vector3Extensions.ZeroOutY(base.transform.position)) <= 30f)
					{
						entity.AddForce(new Force((base.transform.position - entity.transform.position).normalized, 50f, -30f));
					}
				}
				base.GetComponentInChildren<Transform>().GetComponentInChildren<SpriteRenderer>().gameObject.SetActive(false);
				base.Invoke("die", 3f);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000ADD5 File Offset: 0x00008FD5
		private void die()
		{
			Object.Destroy(base.gameObject);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000ADE4 File Offset: 0x00008FE4
		public void EntityTriggerEnter(Collider other)
		{
			DebugMenu.LogEvent("FOUND TRIG " + other.name);
			if (other.isTrigger && other.CompareTag("NPC"))
			{
				this.EXPLDOE();
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000AE30 File Offset: 0x00009030
		public void EntityTriggerStay(Collider other)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000AE33 File Offset: 0x00009033
		public void EntityTriggerExit(Collider other)
		{
		}

		// Token: 0x040000CD RID: 205
		private float throwSpeed = 35f;

		// Token: 0x040000CE RID: 206
		private float gravity = 5f;

		// Token: 0x040000CF RID: 207
		private float startHeight = 5f;

		// Token: 0x040000D0 RID: 208
		private float endHeight = 1f;

		// Token: 0x040000D1 RID: 209
		public AudioManager audioManager;

		// Token: 0x040000D2 RID: 210
		public Entity entity;

		// Token: 0x040000D3 RID: 211
		public SoundObject audThrow;

		// Token: 0x040000D4 RID: 212
		public SoundObject audExplode;

		// Token: 0x040000D5 RID: 213
		public EnvironmentController ec;

		// Token: 0x040000D6 RID: 214
		public Vector3 direction;

		// Token: 0x040000D7 RID: 215
		public Force force;

		// Token: 0x040000D8 RID: 216
		private float height;

		// Token: 0x040000D9 RID: 217
		private bool exploded = false;
	}
}
