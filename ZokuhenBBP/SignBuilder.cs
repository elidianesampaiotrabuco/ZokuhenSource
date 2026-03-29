using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class SignBuilder : StructureBuilder
{
	// Token: 0x060000C9 RID: 201 RVA: 0x000081C4 File Offset: 0x000063C4
	public override void PostOpenCalcGenerate(LevelGenerator lg, Random rng)
	{
		base.PostOpenCalcGenerate(lg, rng);
		RoomController mainHall = lg.Ec.mainHall;
		List<Cell> list = new List<Cell>();
		list = mainHall.GetTilesOfShape(8, false);
		for (int i = 0; i < list.Count; i++)
		{
			if (this.ec.TrapCheck(list[i]))
			{
				list.RemoveAt(i);
				i--;
			}
		}
		Cell cell = null;
		Debug.Log(string.Format("{0} tiles found, placing sign...", list.Count));
		while (list.Count > 0 && cell == null)
		{
			int num = rng.Next(0, list.Count);
			if (list[num].HasAnyHardCoverage || this.ec.TrapCheck(list[num]))
			{
				list.RemoveAt(num);
			}
			else
			{
				cell = list[num];
				Debug.Log(string.Format("Cell found at index {0}, building now...", num));
			}
		}
		if (cell != null)
		{
			ExplosiveSign explosiveSign = Object.Instantiate<ExplosiveSign>(this.signPre, cell.ObjectBase);
			explosiveSign.transform.position = cell.CenterWorldPosition;
			explosiveSign.AssignValue(this.ec);
			cell.HardCoverEntirely();
		}
		Debug.Log("Its builtd?");
	}

	// Token: 0x04000088 RID: 136
	public ExplosiveSign signPre;
}
