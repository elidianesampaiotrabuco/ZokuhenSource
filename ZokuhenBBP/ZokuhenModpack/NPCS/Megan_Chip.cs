using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000020 RID: 32
	public class Megan_Chip : Megan_StateBase
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00006E1D File Offset: 0x0000501D
		public Megan_Chip(Megan megan) : base(megan)
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00006E29 File Offset: 0x00005029
		public override void Enter()
		{
			base.Enter();
			this.megan.PlayAudio("Chip");
			this.megan.ResetAnimaton("chip");
			this.megan.StartCoroutine("chipAnimation");
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00006E66 File Offset: 0x00005066
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00006E70 File Offset: 0x00005070
		public override void OnStateTriggerEnter(Collider other)
		{
		}
	}
}
