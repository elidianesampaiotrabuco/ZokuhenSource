using System;
using Gemu;
using UnityEngine;
using ZokuhenModpack;

// Token: 0x02000023 RID: 35
public class BigDoor : Door, IClickable<int>, IItemAcceptor
{
	// Token: 0x06000089 RID: 137 RVA: 0x00006FBC File Offset: 0x000051BC
	public void SetupPrefab()
	{
		this.sprites = new Sprite[]
		{
			ObjectFunctions.CreateSprite("Structures/BigDoorC", EmptyClass.modInstance.mod.imagePath, 0.5f, 25.6f),
			ObjectFunctions.CreateSprite("Structures/BigDoorO", EmptyClass.modInstance.mod.imagePath, 0.5f, 25.6f)
		};
		this.spriteRenderer = ObjectFunctions.CreateSpriteRender("Door Sprite", false, base.gameObject.transform);
		this.spriteRenderer.sprite = this.sprites[0];
		this.collider = base.gameObject.AddComponent<BoxCollider>();
		this.collider.size = new Vector3(10f, 10f, 0.1f);
		BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
		boxCollider.size = new Vector3(10f, 10f, 0.1f);
		boxCollider.isTrigger = true;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x000070B4 File Offset: 0x000052B4
	public bool ClickableHidden()
	{
		return false;
	}

	// Token: 0x0600008B RID: 139 RVA: 0x000070C8 File Offset: 0x000052C8
	public bool ClickableRequiresNormalHeight()
	{
		return false;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x000070DB File Offset: 0x000052DB
	public void ClickableSighted(int player)
	{
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000070DE File Offset: 0x000052DE
	public void ClickableUnsighted(int player)
	{
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000070E4 File Offset: 0x000052E4
	public void Clicked(int player)
	{
		bool open = this.open;
		this.OpenTimed(this.defaultTime, this.makesNoise);
		if (this.locked)
		{
			this.audMan.PlaySingle(this.audDoorLocked);
		}
		else if (!open)
		{
		}
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00007135 File Offset: 0x00005335
	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		this.Unlock();
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00007140 File Offset: 0x00005340
	public bool ItemFits(Items item)
	{
		return item == 5 && this.locked;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00007160 File Offset: 0x00005360
	public override void Lock(bool cancelTimer)
	{
		if (!this.locked)
		{
			this.audMan.PlaySingle(this.audDoorLock);
		}
		this.aMapTile.SpriteRenderer.sprite = this.mapLockedSprite;
		this.bMapTile.SpriteRenderer.sprite = this.mapLockedSprite;
		base.Lock(cancelTimer);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x000071C4 File Offset: 0x000053C4
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && other.GetComponent<ActivityModifier>().ForceTrigger)
		{
			this.OpenTimed(this.defaultTime, false);
		}
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00007208 File Offset: 0x00005408
	public override void OpenTimed(float time, bool makeNoise)
	{
		if (!this.locked)
		{
			this.collider.enabled = false;
			this.spriteRenderer.sprite = this.sprites[1];
			base.gameObject.layer = 2;
			if (!this.open && this.makesNoise)
			{
				this.audMan.PlaySingle(this.audOpen);
			}
		}
		base.OpenTimed(time, makeNoise);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00007288 File Offset: 0x00005488
	public void OpenTimedWithKey(float time, bool makeNoise)
	{
		if (this.locked)
		{
			this.Unlock();
			this.OpenTimed(time, makeNoise);
		}
		else
		{
			this.OpenTimed(time, makeNoise);
		}
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000072C0 File Offset: 0x000054C0
	public override void Shut()
	{
		this.collider.enabled = true;
		this.spriteRenderer.sprite = this.sprites[0];
		if (this.open && this.makesNoise)
		{
			this.audMan.PlaySingle(this.audClose);
		}
		base.Shut();
	}

	// Token: 0x06000096 RID: 150 RVA: 0x00007324 File Offset: 0x00005524
	private void Start()
	{
		this.aMapTile = this.ec.map.AddExtraTile(base.aTile.position);
		this.aMapTile.SpriteRenderer.sprite = this.mapUnlockedSprite;
		this.aMapTile.SpriteRenderer.color = base.aTile.room.color;
		this.aMapTile.transform.rotation = Directions.ToUiRotation(this.direction);
		this.bMapTile = this.ec.map.AddExtraTile(base.bTile.position);
		this.bMapTile.SpriteRenderer.sprite = this.mapUnlockedSprite;
		this.bMapTile.transform.rotation = Directions.ToUiRotation(Directions.GetOpposite(this.direction));
		this.bMapTile.SpriteRenderer.color = base.bTile.room.color;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00007424 File Offset: 0x00005624
	public override void Unlock()
	{
		if (this.locked)
		{
			this.audMan.PlaySingle(this.audDoorUnlock);
		}
		this.aMapTile.SpriteRenderer.sprite = this.mapUnlockedSprite;
		this.bMapTile.SpriteRenderer.sprite = this.mapUnlockedSprite;
		base.Unlock();
	}

	// Token: 0x0400005D RID: 93
	public Sprite[] sprites;

	// Token: 0x0400005E RID: 94
	public SoundObject audOpen;

	// Token: 0x0400005F RID: 95
	public SoundObject audClose;

	// Token: 0x04000060 RID: 96
	public AudioManager audMan;

	// Token: 0x04000061 RID: 97
	private MapTile bMapTile;

	// Token: 0x04000062 RID: 98
	private MapTile aMapTile;

	// Token: 0x04000063 RID: 99
	[SerializeField]
	private Sprite mapLockedSprite;

	// Token: 0x04000064 RID: 100
	[SerializeField]
	private Sprite mapUnlockedSprite;

	// Token: 0x04000065 RID: 101
	public SoundObject audDoorKnock;

	// Token: 0x04000066 RID: 102
	public SoundObject audDoorUnlock;

	// Token: 0x04000067 RID: 103
	public SoundObject audDoorLock;

	// Token: 0x04000068 RID: 104
	public SoundObject audDoorLocked;

	// Token: 0x04000069 RID: 105
	public BoxCollider collider;

	// Token: 0x0400006A RID: 106
	[SerializeField]
	private float defaultTime = 3f;

	// Token: 0x0400006B RID: 107
	private SpriteRenderer spriteRenderer;
}
