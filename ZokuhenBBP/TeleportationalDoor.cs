using System;
using Gemu;
using UnityEngine;
using ZokuhenModpack;

// Token: 0x02000050 RID: 80
public class TeleportationalDoor : EnvironmentObject, IClickable<int>
{
	// Token: 0x06000128 RID: 296 RVA: 0x00009BFC File Offset: 0x00007DFC
	public bool ClickableHidden()
	{
		return false;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00009C10 File Offset: 0x00007E10
	public bool ClickableRequiresNormalHeight()
	{
		return true;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00009C23 File Offset: 0x00007E23
	public void ClickableSighted(int player)
	{
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00009C26 File Offset: 0x00007E26
	public void ClickableUnsighted(int player)
	{
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00009C29 File Offset: 0x00007E29
	public void AssignValue(EnvironmentController ec)
	{
		this.ec = ec;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00009C34 File Offset: 0x00007E34
	public void Clicked(int player)
	{
		PlayerManager player2 = Singleton<CoreGameManager>.Instance.GetPlayer(player);
		player2.transform.position = this.ec.CellFromPosition(this.outputDoor.transform.position).CenterWorldPosition;
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00009C7C File Offset: 0x00007E7C
	public void SetupPrefab()
	{
		base.gameObject.layer = LayerStuffs.iClickableLayer;
		this.spriteRenderer = ObjectFunctions.CreateSpriteRender("Goofy ahh", true, base.transform);
		this.spriteRenderer.gameObject.layer = LayerStuffs.billboardLayer;
		this.spriteRenderer.material = ZokuhenUtils.nonBillboardSprite;
		this.spriteRenderer.sprite = ObjectFunctions.CreateSprite("Structures/Door_Teleportation", EmptyClass.modInstance.mod.imagePath, 0.5f, 25.6f);
		SphereCollider component = base.GetComponent<SphereCollider>();
		component.radius = 2f;
		component.isTrigger = true;
		base.GetComponent<Rigidbody>().constraints = 126;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00009D3C File Offset: 0x00007F3C
	public void Setup(Cell cell, EnvironmentController ec, Random cRNG)
	{
		this.AssignValue(ec);
		this.spriteRenderer = base.GetComponentInChildren<SpriteRenderer>();
		Direction direction = cell.AllWallDirections[cRNG.Next(cell.AllWallDirections.Count)];
		this.spriteRenderer.transform.Translate(Directions.ToVector3(direction) * 4.9f);
		base.GetComponent<SphereCollider>().center = Directions.ToVector3(direction) * 3f;
		this.spriteRenderer.transform.eulerAngles = Directions.ToRotation(direction).eulerAngles;
	}

	// Token: 0x040000B1 RID: 177
	public TeleportationalDoor outputDoor;

	// Token: 0x040000B2 RID: 178
	public WeightedItemObject[] lootTabel;

	// Token: 0x040000B3 RID: 179
	public SpriteRenderer spriteRenderer;
}
