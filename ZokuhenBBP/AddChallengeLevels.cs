using System;
using UnityEngine;

// Token: 0x0200005A RID: 90
public class AddChallengeLevels : MonoBehaviour
{
	// Token: 0x0600015A RID: 346 RVA: 0x0000AA44 File Offset: 0x00008C44
	private Transform FINDINACTIVETRASNFORMOBJECT(string name)
	{
		foreach (Transform transform in Object.FindObjectsOfType<Transform>(true))
		{
			if (transform.name == name)
			{
				return transform;
			}
		}
		Debug.LogError(" ya dun fucked it up");
		return null;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0000AA9F File Offset: 0x00008C9F
	public void AddContnet()
	{
	}
}
