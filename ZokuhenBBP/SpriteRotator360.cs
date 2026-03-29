using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class SpriteRotator360 : MonoBehaviour
{
	// Token: 0x060000DA RID: 218 RVA: 0x000086E6 File Offset: 0x000068E6
	private void Start()
	{
		this.angleRange = (float)(360 / this.sprites.Length);
		this.cam = Camera.main.transform;
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00008710 File Offset: 0x00006910
	private void Update()
	{
		if (this.cam == null)
		{
			this.cam = Camera.main.transform;
		}
		else
		{
			float num = Mathf.Atan2(this.cam.position.z - base.transform.position.z, this.cam.position.x - base.transform.position.x) * 57.29578f;
			num += base.transform.eulerAngles.y;
			if (num < 0f)
			{
				num += 360f;
			}
			else if (num >= 360f)
			{
				num -= 360f;
			}
			int num2 = Mathf.RoundToInt(num / this.angleRange);
			while (num2 < 0 || num2 >= this.sprites.Length)
			{
				num2 += (int)((float)(-1 * this.sprites.Length) * Mathf.Sign((float)num2));
			}
			if (this.spriteRenderer != null && this.spriteSprites.ContainsKey(this.currentAnim))
			{
				this.spriteRenderer.sprite = this.spriteSprites[this.currentAnim][(num2 + this.offset) % this.sprites.Length];
			}
		}
	}

	// Token: 0x060000DC RID: 220 RVA: 0x0000887A File Offset: 0x00006A7A
	public void SetSprite(string newSprite)
	{
		this.currentAnim = newSprite;
	}

	// Token: 0x04000092 RID: 146
	public int offset;

	// Token: 0x04000093 RID: 147
	private Transform cam;

	// Token: 0x04000094 RID: 148
	public SpriteRenderer spriteRenderer;

	// Token: 0x04000095 RID: 149
	public Sprite[] sprites = new Sprite[0];

	// Token: 0x04000096 RID: 150
	public string currentAnim;

	// Token: 0x04000097 RID: 151
	public Dictionary<string, Sprite[]> spriteSprites = new Dictionary<string, Sprite[]>();

	// Token: 0x04000098 RID: 152
	private float angleRange;
}
