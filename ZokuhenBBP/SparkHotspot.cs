using System;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class SparkHotspot : MonoBehaviour, IClickable<int>
{
	// Token: 0x06000145 RID: 325 RVA: 0x0000A4C0 File Offset: 0x000086C0
	public bool ClickableHidden()
	{
		return false;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x0000A4D4 File Offset: 0x000086D4
	public bool ClickableRequiresNormalHeight()
	{
		return false;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x0000A4E7 File Offset: 0x000086E7
	public void ClickableSighted(int player)
	{
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0000A4EA File Offset: 0x000086EA
	public void ClickableUnsighted(int player)
	{
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000A4ED File Offset: 0x000086ED
	public void Clicked(int playerNumber)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(playerNumber).plm.AddStamina(25f, true);
		Object.Destroy(base.gameObject);
	}
}
