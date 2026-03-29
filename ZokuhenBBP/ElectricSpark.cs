using System;
using UnityEngine;
using ZokuhenModpack;
using ZokuhenModpack.NPCS;

// Token: 0x02000055 RID: 85
public class ElectricSpark : MonoBehaviour, IEntityTrigger
{
	// Token: 0x0600013D RID: 317 RVA: 0x0000A267 File Offset: 0x00008467
	public void SetupAudio()
	{
		this.audMan = base.gameObject.CreatePropagatedAudioManager(25f, 50f);
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000A288 File Offset: 0x00008488
	public void Beep()
	{
		this.ec = Object.FindObjectOfType<EnvironmentController>();
		this.entity = base.GetComponent<Entity>();
		if (this.ec != null)
		{
			DebugMenu.LogEvent("Im gonna fucking scream");
			this.entity.Initialize(this.ec, base.transform.position);
			this.entity.SetActive(true);
			this.entity.Enable(true);
			this.entity.OnEntityMoveInitialCollision += new Entity.OnEntityMoveCollisionFunction(this.OnEntityMoveCollision);
		}
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000A31C File Offset: 0x0000851C
	public void EntityTriggerEnter(Collider other)
	{
		DebugMenu.LogEvent("Detected");
		if (this.flying)
		{
			DebugMenu.LogEvent("FOUND TRIG " + other.name);
			if (other.isTrigger && other.CompareTag("NPC"))
			{
				if (other.GetComponent<NPC>().GetType() != typeof(Scintilla))
				{
					other.GetComponent<Entity>().AddForce(new Force(-other.transform.forward, 40f, -40f));
					Object.Destroy(base.gameObject);
				}
			}
			if (other.CompareTag("Player"))
			{
				other.GetComponent<Entity>().AddForce(new Force(-other.transform.forward, 40f, -40f));
				Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06000140 RID: 320 RVA: 0x0000A422 File Offset: 0x00008622
	public void EntityTriggerStay(Collider other)
	{
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000A425 File Offset: 0x00008625
	public void EntityTriggerExit(Collider other)
	{
	}

	// Token: 0x06000142 RID: 322 RVA: 0x0000A428 File Offset: 0x00008628
	private void OnEntityMoveCollision(RaycastHit hit)
	{
		Object.Destroy(base.gameObject);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000A438 File Offset: 0x00008638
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

	// Token: 0x040000BA RID: 186
	public Entity entity;

	// Token: 0x040000BB RID: 187
	private bool flying = true;

	// Token: 0x040000BC RID: 188
	public EnvironmentController ec;

	// Token: 0x040000BD RID: 189
	public Scintilla scintilla;

	// Token: 0x040000BE RID: 190
	public AudioManager audMan;

	// Token: 0x040000BF RID: 191
	public SoundObject loopAud;
}
