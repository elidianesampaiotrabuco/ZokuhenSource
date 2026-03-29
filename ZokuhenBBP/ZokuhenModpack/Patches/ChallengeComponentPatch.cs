using System;
using HarmonyLib;

namespace ZokuhenModpack.Patches
{
	// Token: 0x02000054 RID: 84
	[HarmonyPatch(typeof(BaseGameManager))]
	[HarmonyPatch("BeginPlay")]
	public class ChallengeComponentPatch
	{
		// Token: 0x0600013B RID: 315 RVA: 0x0000A1FC File Offset: 0x000083FC
		public static void Prefix(BaseGameManager __instance)
		{
			if (Singleton<CoreGameManager>.Instance.sceneObject.levelTitle == "NM")
			{
				__instance.gameObject.AddComponent<NpcMayhemManager>();
				__instance.gameObject.GetComponent<NpcMayhemManager>().baseGameManager = __instance;
				__instance.gameObject.GetComponent<NpcMayhemManager>().ec = __instance.Ec;
			}
		}
	}
}
