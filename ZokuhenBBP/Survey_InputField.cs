using System;
using TMPro;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class Survey_InputField : MonoBehaviour
{
	// Token: 0x060000C5 RID: 197 RVA: 0x0000807C File Offset: 0x0000627C
	private void Start()
	{
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000807F File Offset: 0x0000627F
	public void Refresh()
	{
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00008084 File Offset: 0x00006284
	private void Update()
	{
		if (Input.anyKeyDown && this.currentPromptAnswer.Length < 128 && Input.inputString.Length > 0 && (char.IsLetter(Input.inputString, 0) || char.IsNumber(Input.inputString, 0)))
		{
			this.currentPromptAnswer += Input.inputString[0].ToString();
		}
		if (Input.GetKeyDown(32))
		{
			this.currentPromptAnswer += " ";
		}
		if (this.currentPromptAnswer.Length > 0 && Input.GetKeyDown(8))
		{
			this.currentPromptAnswer = this.currentPromptAnswer.Remove(this.currentPromptAnswer.Length - 1);
		}
		if (this.currentPromptAnswer != "" && Input.GetKeyDown(13))
		{
			this.currentPromptAnswer = "";
		}
		this.inputText.text = this.currentPromptAnswer;
	}

	// Token: 0x04000086 RID: 134
	private string currentPromptAnswer = "";

	// Token: 0x04000087 RID: 135
	public TextMeshPro inputText;
}
