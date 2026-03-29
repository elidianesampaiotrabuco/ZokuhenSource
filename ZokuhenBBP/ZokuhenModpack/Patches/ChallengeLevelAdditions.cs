using System;
using HarmonyLib;

namespace ZokuhenModpack.Patches
{
	// Token: 0x02000059 RID: 89
	[HarmonyPatch(typeof(MainModeButtonController))]
	[HarmonyPatch("OnEnable")]
	public class ChallengeLevelAdditions
	{
		// Token: 0x06000158 RID: 344 RVA: 0x0000A9FC File Offset: 0x00008BFC
		public static void Prefix(MainModeButtonController __instance)
		{
			if (__instance.GetComponent<AddChallengeLevels>() == null)
			{
				__instance.gameObject.AddComponent<AddChallengeLevels>();
				__instance.gameObject.GetComponent<AddChallengeLevels>().AddContnet();
			}
		}
	}
}
