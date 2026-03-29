using System;
using Gemu;
using UnityEngine;

namespace ZokuhenModpack
{
	// Token: 0x02000003 RID: 3
	public class ZokuhenUtils
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00004464 File Offset: 0x00002664
		public static Material billboardSprite
		{
			get
			{
				return ObjectFunctions.FindResourceOfName<Material>("SpriteStandard_Billboard", null);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00004484 File Offset: 0x00002684
		public static Material nonBillboardSprite
		{
			get
			{
				return ObjectFunctions.FindResourceOfName<Material>("SpriteStandard_NoBillboard", null);
			}
		}
	}
}
