using System;
using Gemu;
using UnityEngine;
using ZokuhenModpack;

namespace Zokuhen.CustomItems
{
	// Token: 0x02000058 RID: 88
	public class ITM_Grenade : Item, IEntityTrigger
	{
		// Token: 0x0600014D RID: 333 RVA: 0x0000A5C4 File Offset: 0x000087C4
		public void SetupPrefab(Entity entity)
		{
			this.entity = entity;
			this.audioManager = base.gameObject.CreatePropagatedAudioManager(25f, 250f);
			this.audExplode = ObjectFunctions.CreateSound("Item/Grenade_Explode", EmptyClass.getAudioPath, new SoundMetadata(1, Color.white), "Sign_Explode", "wav", true);
			this.audThrow = ObjectFunctions.CreateSound("Item/Grenade_Throw", EmptyClass.getAudioPath, new SoundMetadata(1, Color.white), "Grenade_Launch", "wav", true);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000A64C File Offset: 0x0000884C
		public override bool Use(PlayerManager pm)
		{
			this.Spawn(pm.ec, pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, this.throwSpeed);
			this.audioManager.PlaySingle(this.audThrow);
			return true;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000A6AC File Offset: 0x000088AC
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

		// Token: 0x06000150 RID: 336 RVA: 0x0000A77C File Offset: 0x0000897C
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

		// Token: 0x06000151 RID: 337 RVA: 0x0000A7F9 File Offset: 0x000089F9
		private void OnEntityMoveCollision(RaycastHit hit)
		{
			this.EXPLDOE();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000A804 File Offset: 0x00008A04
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
						entity.AddForce(new Force(-(base.transform.position - entity.transform.position).normalized, 50f, -30f));
					}
				}
				foreach (Window window in Object.FindObjectsOfType<Window>())
				{
					if (Vector3.Distance(Vector3Extensions.ZeroOutY(window.transform.position), Vector3Extensions.ZeroOutY(base.transform.position)) <= 30f)
					{
						window.Break(false);
					}
				}
				base.GetComponentInChildren<Transform>().GetComponentInChildren<SpriteRenderer>().gameObject.SetActive(false);
				base.Invoke("die", 3f);
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000A95B File Offset: 0x00008B5B
		private void die()
		{
			Object.Destroy(base.gameObject);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000A96C File Offset: 0x00008B6C
		public void EntityTriggerEnter(Collider other)
		{
			DebugMenu.LogEvent("FOUND TRIG " + other.name);
			if (other.isTrigger && other.CompareTag("NPC"))
			{
				this.EXPLDOE();
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		public void EntityTriggerStay(Collider other)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000A9BB File Offset: 0x00008BBB
		public void EntityTriggerExit(Collider other)
		{
		}

		// Token: 0x040000C0 RID: 192
		private float throwSpeed = 35f;

		// Token: 0x040000C1 RID: 193
		private float gravity = 5f;

		// Token: 0x040000C2 RID: 194
		private float startHeight = 5f;

		// Token: 0x040000C3 RID: 195
		private float endHeight = 1f;

		// Token: 0x040000C4 RID: 196
		public AudioManager audioManager;

		// Token: 0x040000C5 RID: 197
		public Entity entity;

		// Token: 0x040000C6 RID: 198
		public SoundObject audThrow;

		// Token: 0x040000C7 RID: 199
		public SoundObject audExplode;

		// Token: 0x040000C8 RID: 200
		public EnvironmentController ec;

		// Token: 0x040000C9 RID: 201
		public Vector3 direction;

		// Token: 0x040000CA RID: 202
		public Force force;

		// Token: 0x040000CB RID: 203
		private float height;

		// Token: 0x040000CC RID: 204
		private bool exploded = false;
	}
}
