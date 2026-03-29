using System;
using MTM101BaldAPI.Reflection;
using UnityEngine;

namespace ZokuhenModpack
{
	// Token: 0x02000034 RID: 52
	public static class ZMP_Extensions
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x0000854C File Offset: 0x0000674C
		public static PropagatedAudioManager CreatePropagatedAudioManager(this GameObject target, float minDistance = 25f, float maxDistance = 50f)
		{
			PropagatedAudioManager propagatedAudioManager = target.AddComponent<PropagatedAudioManager>();
			ReflectionHelpers.ReflectionSetVariable(propagatedAudioManager, "minDistance", minDistance);
			ReflectionHelpers.ReflectionSetVariable(propagatedAudioManager, "maxDistance", maxDistance);
			return propagatedAudioManager;
		}
	}
}
