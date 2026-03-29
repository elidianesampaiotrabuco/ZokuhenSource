using System;
using System.Collections;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000015 RID: 21
	public class ScintillaHotSpot : MonoBehaviour, IClickable<int>
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00005910 File Offset: 0x00003B10
		public bool ClickableHidden()
		{
			return !this.CHARGED;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000592C File Offset: 0x00003B2C
		public bool ClickableRequiresNormalHeight()
		{
			return false;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000593F File Offset: 0x00003B3F
		public void ClickableSighted(int player)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005942 File Offset: 0x00003B42
		public void ClickableUnsighted(int player)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005948 File Offset: 0x00003B48
		public void Clicked(int playerNumber)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(playerNumber);
			if (this.CHARGED)
			{
				base.StartCoroutine(this.PlayerEffection(player));
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005B8C File Offset: 0x00003D8C
		private IEnumerator PlayerEffection(PlayerManager player)
		{
			this.scintilla.PlayAudio("Spark");
			this.CHARGED = false;
			player.ec.AddTimeScale(this.tsm);
			player.plm.staminaDrop -= 5f;
			yield return new WaitForSeconds(15f);
			player.plm.staminaDrop += 10f;
			player.ec.RemoveTimeScale(this.tsm);
			Singleton<CoreGameManager>.Instance.audMan.PlaySingle(this.scintilla.audioBank.GetSound("Fry"));
			player.Am.moveMods.Add(this.scintilla.burn);
			yield return new WaitForSeconds(15f);
			player.Am.moveMods.Remove(this.scintilla.burn);
			player.plm.staminaDrop -= 5f;
			this.CHARGED = true;
			yield break;
		}

		// Token: 0x04000039 RID: 57
		public Scintilla scintilla;

		// Token: 0x0400003A RID: 58
		private bool CHARGED = true;

		// Token: 0x0400003B RID: 59
		private TimeScaleModifier tsm = new TimeScaleModifier(0.5f, 0.5f, 1.5f);
	}
}
