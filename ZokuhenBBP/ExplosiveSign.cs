using System;
using Gemu;
using UnityEngine;
using ZokuhenModpack;

// Token: 0x02000027 RID: 39
public class ExplosiveSign : EnvironmentObject
{
	// Token: 0x060000A4 RID: 164 RVA: 0x00007565 File Offset: 0x00005765
	public void AssignValue(EnvironmentController ec)
	{
		this.ec = ec;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00007570 File Offset: 0x00005770
	public void SetupPrefab()
	{
		SpriteRenderer spriteRenderer = ObjectFunctions.CreateSpriteRender("Goofy ahh", true, base.transform);
		spriteRenderer.sprite = ObjectFunctions.CreateSprite("Structures/ExplosiveSign", EmptyClass.modInstance.mod.imagePath, 0.6f, 32f);
		spriteRenderer.gameObject.layer = LayerStuffs.billboardLayer;
		spriteRenderer.sortingLayerID = 12;
		SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
		sphereCollider.radius = 5f;
		sphereCollider.isTrigger = true;
		this.audMan = base.gameObject.CreatePropagatedAudioManager(25f, 250f);
		this.audExplode = ObjectFunctions.CreateSound("Structures/sign_explode", EmptyClass.getAudioPath, new SoundMetadata(1, Color.white), "Sign_Explode", "wav", true);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00007640 File Offset: 0x00005840
	private void OnTriggerEnter(Collider other)
	{
		if (!this.boomed)
		{
			Entity component = other.GetComponent<Entity>();
			if (component != null)
			{
				component.AddForce(new Force(-component.transform.forward, 50f, -40f));
				foreach (Entity entity in Object.FindObjectsOfType<Entity>())
				{
					if (entity != component)
					{
						if (Vector3.Distance(entity.transform.position, base.transform.position) <= 30f)
						{
							entity.AddForce(new Force(-entity.transform.forward, 50f, -40f));
						}
					}
				}
				this.audMan.PlaySingle(this.audExplode);
				base.transform.Translate(Vector3.up * 100f);
				Debug.Log("Time ttttt");
				this.boomed = true;
			}
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00007760 File Offset: 0x00005960
	private void Start()
	{
		this.brainrot = base.transform.position;
		if (this.audMan == null)
		{
			this.audMan = base.GetComponent<PropagatedAudioManager>();
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000077A0 File Offset: 0x000059A0
	private void Update()
	{
		if (this.boomed)
		{
			this.ReignitionTime -= Time.deltaTime * this.ec.EnvironmentTimeScale;
			if (this.ReignitionTime <= 0f)
			{
				DebugMenu.LogEvent("ITS TIME");
				base.transform.position = this.brainrot;
				this.ReignitionTime = Random.Range(15f, 60f);
				this.boomed = false;
			}
		}
	}

	// Token: 0x0400006D RID: 109
	public float ReignitionTime = 30f;

	// Token: 0x0400006E RID: 110
	public AudioManager audMan;

	// Token: 0x0400006F RID: 111
	private Vector3 brainrot;

	// Token: 0x04000070 RID: 112
	public SoundObject audExplode;

	// Token: 0x04000071 RID: 113
	private bool boomed = false;
}
