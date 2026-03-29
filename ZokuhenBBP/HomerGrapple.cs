using System;
using UnityEngine;
using ZokuhenModpack;
using ZokuhenModpack.NPCS;

// Token: 0x0200006A RID: 106
public class HomerGrapple : MonoBehaviour, IEntityTrigger
{
	// Token: 0x06000190 RID: 400 RVA: 0x0000B452 File Offset: 0x00009652
	public void SetupAudio()
	{
		this.audMan = base.gameObject.CreatePropagatedAudioManager(25f, 50f);
		this.lineRenderer.startColor = Color.black;
		this.lineRenderer.endColor = Color.black;
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000B492 File Offset: 0x00009692
	private void Start()
	{
		this.entity = base.GetComponent<Entity>();
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000B4A4 File Offset: 0x000096A4
	public void Fire(EnvironmentController ec)
	{
		this.ec = ec;
		this.entity.Initialize(ec, base.transform.position);
		this.entity.SetActive(true);
		this.entity.Enable(true);
		this.entity.OnEntityMoveInitialCollision += new Entity.OnEntityMoveCollisionFunction(this.OnEntityMoveCollision);
		this.audMan.SetLoop(true);
		this.audMan.QueueAudio(this.loopAud);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000B524 File Offset: 0x00009724
	public void EntityTriggerEnter(Collider other)
	{
		DebugMenu.LogEvent("Detected");
		if (this.flying)
		{
			DebugMenu.LogEvent("FOUND TRIG " + other.name);
			if (other.isTrigger && (other.CompareTag("NPC") || other.CompareTag("Player")))
			{
				if (other.GetComponent<Entity>() != this.homer.GetComponent<Entity>())
				{
					this.moveMod.movementAddend = -this.entity.InternalMovement;
					this.flying = false;
					other.GetComponent<Entity>().ExternalActivity.moveMods.Add(this.moveMod);
					this.currentEntity = other.GetComponent<Entity>();
					this.caughtEntity = true;
				}
			}
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000B606 File Offset: 0x00009806
	public void EntityTriggerStay(Collider other)
	{
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000B609 File Offset: 0x00009809
	public void EntityTriggerExit(Collider other)
	{
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000B60C File Offset: 0x0000980C
	private void Update()
	{
		if (this.entity != null)
		{
			this.lineRenderer.SetPositions(new Vector3[]
			{
				base.transform.position,
				this.homer.transform.position
			});
			if (this.ec != null)
			{
				if (this.flying)
				{
					this.entity.UpdateInternalMovement(base.transform.forward * 25f * this.ec.EnvironmentTimeScale);
				}
				else if (this.caughtEntity)
				{
					this.entity.UpdateInternalMovement(-base.transform.forward * 25f * this.ec.EnvironmentTimeScale);
				}
			}
			if (this.caughtEntity)
			{
				if (this.currentEntity != null)
				{
					if ((this.currentEntity.transform.position - this.homer.transform.position).magnitude <= 2f)
					{
						this.caughtEntity = false;
						this.currentEntity.ExternalActivity.moveMods.Remove(this.moveMod);
						this.homer.OnCatch();
					}
				}
			}
			if (this.caughtWall)
			{
				if ((base.transform.position - this.homer.transform.position).magnitude <= 2f)
				{
					this.caughtWall = false;
					this.homer.GetComponent<ActivityModifier>().moveMods.Remove(this.moveMod);
				}
			}
		}
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000B810 File Offset: 0x00009A10
	private void OnEntityMoveCollision(RaycastHit hit)
	{
		if (hit.transform.gameObject.layer == 0)
		{
			this.moveMod.movementAddend = this.entity.InternalMovement;
			this.homer.GetComponent<ActivityModifier>().moveMods.Add(this.moveMod);
			this.flying = false;
			this.caughtWall = true;
		}
	}

	// Token: 0x040000E8 RID: 232
	public Entity entity;

	// Token: 0x040000E9 RID: 233
	private bool flying = true;

	// Token: 0x040000EA RID: 234
	public Homer homer;

	// Token: 0x040000EB RID: 235
	public AudioManager audMan;

	// Token: 0x040000EC RID: 236
	public SoundObject loopAud;

	// Token: 0x040000ED RID: 237
	private EnvironmentController ec;

	// Token: 0x040000EE RID: 238
	public LineRenderer lineRenderer;

	// Token: 0x040000EF RID: 239
	private MovementModifier moveMod = new MovementModifier(Vector3.zero, 1f);

	// Token: 0x040000F0 RID: 240
	private bool caughtEntity = false;

	// Token: 0x040000F1 RID: 241
	private bool caughtWall = false;

	// Token: 0x040000F2 RID: 242
	private Entity currentEntity;
}
