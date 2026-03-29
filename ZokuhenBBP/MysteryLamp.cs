using System;
using System.Collections;
using Gemu;
using UnityEngine;
using ZokuhenModpack;

// Token: 0x02000028 RID: 40
public class MysteryLamp : EnvironmentObject, IClickable<int>
{
	// Token: 0x060000AA RID: 170 RVA: 0x00007844 File Offset: 0x00005A44
	public void SetupPrefab()
	{
		this.spriteRenderer = ObjectFunctions.CreateSpriteRender("Goofy ahh", true, base.transform);
		this.sprites = new Sprite[]
		{
			ObjectFunctions.CreateSprite("Structures/MysteriousLamp", EmptyClass.modInstance.mod.imagePath, 0.48f, 27f),
			ObjectFunctions.CreateSprite("Structures/MysteriousLampPip", EmptyClass.modInstance.mod.imagePath, 0.48f, 27f)
		};
		this.spriteRenderer.sprite = this.sprites[0];
		this.spriteRenderer.gameObject.layer = LayerStuffs.billboardLayer;
		this.spriteRenderer.sortingLayerID = 12;
		SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
		sphereCollider.radius = 5f;
		sphereCollider.isTrigger = true;
		this.audMan = base.gameObject.CreatePropagatedAudioManager(25f, 250f);
		GemuExtensions.SetSubcolor(this.audMan, Color.magenta);
		GemuExtensions.SetSuboveride(this.audMan, true);
		this.audPip = ObjectFunctions.CreateSound("Structures/pip_popout", EmptyClass.getAudioPath, new SoundMetadata(0, Color.magenta), "Pip_Popout", "wav", true);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00007984 File Offset: 0x00005B84
	public bool ClickableHidden()
	{
		return !this.inAction;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x000079A0 File Offset: 0x00005BA0
	public bool ClickableRequiresNormalHeight()
	{
		return true;
	}

	// Token: 0x060000AD RID: 173 RVA: 0x000079B3 File Offset: 0x00005BB3
	public void ClickableSighted(int player)
	{
	}

	// Token: 0x060000AE RID: 174 RVA: 0x000079B6 File Offset: 0x00005BB6
	public void ClickableUnsighted(int player)
	{
	}

	// Token: 0x060000AF RID: 175 RVA: 0x000079B9 File Offset: 0x00005BB9
	public void AssignValue(EnvironmentController ec)
	{
		this.ec = ec;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000079C3 File Offset: 0x00005BC3
	public void Clicked(int player)
	{
		this.currentPlayer = Singleton<CoreGameManager>.Instance.GetPlayer(player);
		this.BeginPipping();
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000079DE File Offset: 0x00005BDE
	public void BeginPipping()
	{
		this.inAction = true;
		this.spriteRenderer.sprite = this.sprites[1];
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00007ADC File Offset: 0x00005CDC
	private IEnumerator bendTime()
	{
		this.ec.AddTimeScale(this.lold);
		yield return new WaitForSeconds(15f);
		this.ec.RemoveTimeScale(this.lold);
		yield break;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00007AFC File Offset: 0x00005CFC
	private void WarpNotebook()
	{
		Notebook[] array = Object.FindObjectsOfType<Notebook>();
		Notebook notebook = array[new Random().Next(array.Length)];
		notebook.transform.position = new Vector3(this.currentPlayer.transform.forward.x, notebook.transform.position.y, this.currentPlayer.transform.forward.z);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00007B6C File Offset: 0x00005D6C
	public void PreformTrickery()
	{
		switch (new Random().Next(3))
		{
		}
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00007BA4 File Offset: 0x00005DA4
	private void Start()
	{
		this.usesLeft = Random.Range(1, 4);
		if (this.spriteRenderer == null)
		{
			this.spriteRenderer = base.GetComponentInChildren<SpriteRenderer>();
		}
		if (this.audMan == null)
		{
			this.audMan = base.GetComponentInChildren<PropagatedAudioManager>();
		}
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00007C04 File Offset: 0x00005E04
	private void Update()
	{
		if (this.provoked)
		{
			this.coolDown -= Time.deltaTime * this.ec.EnvironmentTimeScale;
			if (this.coolDown <= 0f)
			{
				this.coolDown = Random.Range(30f, 60f);
				this.spriteRenderer.sprite = this.sprites[0];
				this.provoked = false;
			}
		}
	}

	// Token: 0x04000072 RID: 114
	public Sprite[] sprites;

	// Token: 0x04000073 RID: 115
	private int usesLeft = 3;

	// Token: 0x04000074 RID: 116
	private float coolDown = 30f;

	// Token: 0x04000075 RID: 117
	private SpriteRenderer spriteRenderer;

	// Token: 0x04000076 RID: 118
	public AudioManager audMan;

	// Token: 0x04000077 RID: 119
	public SoundObject audPip;

	// Token: 0x04000078 RID: 120
	public WeightedItemObject[] lootTabel;

	// Token: 0x04000079 RID: 121
	private PlayerManager currentPlayer;

	// Token: 0x0400007A RID: 122
	private TimeScaleModifier lold = new TimeScaleModifier(0.1f, 0.1f, 1f);

	// Token: 0x0400007B RID: 123
	private bool provoked = false;

	// Token: 0x0400007C RID: 124
	private bool inAction = true;
}
