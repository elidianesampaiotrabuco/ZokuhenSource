using System;
using Gemu;
using UnityEngine;
using ZokuhenModpack;
using ZokuhenModpack.NPCS;

// Token: 0x0200002C RID: 44
public class Fireball : MonoBehaviour, IEntityTrigger
{
	// Token: 0x060000BD RID: 189 RVA: 0x00007E50 File Offset: 0x00006050
	public void SetupAudio()
	{
		this.audMan = base.gameObject.CreatePropagatedAudioManager(25f, 50f);
		this.loopAud = ObjectFunctions.CreateSound("fireball_loop", EmptyClass.modInstance.mod.audioPath, new SoundMetadata(1, Color.red), "Fireball_Loop", "wav", true);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00007EB0 File Offset: 0x000060B0
	public void Beep()
	{
		this.ec = this.plasma.ec;
		this.entity = base.GetComponent<Entity>();
		this.entity.Initialize(this.ec, base.transform.position);
		this.entity.SetActive(true);
		this.entity.Enable(true);
		this.entity.OnEntityMoveInitialCollision += new Entity.OnEntityMoveCollisionFunction(this.OnEntityMoveCollision);
		this.audMan.SetLoop(true);
		this.audMan.QueueAudio(this.loopAud);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00007F4C File Offset: 0x0000614C
	public void EntityTriggerEnter(Collider other)
	{
		DebugMenu.LogEvent("Detected");
		if (this.flying)
		{
			DebugMenu.LogEvent("FOUND TRIG " + other.name);
			if (other.isTrigger && other.CompareTag("NPC"))
			{
				if (other.GetComponent<NPC>().GetType() != typeof(Plasma))
				{
					this.plasma.BurnEntity(other.GetComponent<NPC>());
				}
			}
		}
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00007FDF File Offset: 0x000061DF
	public void EntityTriggerStay(Collider other)
	{
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00007FE2 File Offset: 0x000061E2
	public void EntityTriggerExit(Collider other)
	{
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00007FE8 File Offset: 0x000061E8
	private void Update()
	{
		if (this.flying)
		{
			if (this.entity != null && this.ec != null)
			{
				this.entity.UpdateInternalMovement(base.transform.forward * 25f * this.ec.EnvironmentTimeScale);
			}
		}
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x0000805D File Offset: 0x0000625D
	private void OnEntityMoveCollision(RaycastHit hit)
	{
		Object.Destroy(base.gameObject);
	}

	// Token: 0x04000080 RID: 128
	public Entity entity;

	// Token: 0x04000081 RID: 129
	private bool flying = true;

	// Token: 0x04000082 RID: 130
	public EnvironmentController ec;

	// Token: 0x04000083 RID: 131
	public Plasma plasma;

	// Token: 0x04000084 RID: 132
	public AudioManager audMan;

	// Token: 0x04000085 RID: 133
	public SoundObject loopAud;
}
