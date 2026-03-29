using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class CraterBuilder : StructureBuilder
{
	// Token: 0x06000085 RID: 133 RVA: 0x00006E74 File Offset: 0x00005074
	public override void PostOpenCalcGenerate(LevelGenerator lg, Random rng)
	{
		base.PostOpenCalcGenerate(lg, rng);
		RoomController mainHall = lg.Ec.mainHall;
		List<Cell> list = new List<Cell>();
		list = mainHall.GetTilesOfShape(1, false);
		for (int i = 0; i < list.Count; i++)
		{
			if (this.ec.TrapCheck(list[i]))
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (list.Count == 0)
		{
			list = mainHall.GetTilesOfShape(2, false);
		}
		Cell cell = null;
		while (list.Count > 0 && cell == null)
		{
			int index = rng.Next(0, list.Count);
			if (list[index].HasAnyHardCoverage || this.ec.TrapCheck(list[index]))
			{
				list.RemoveAt(index);
			}
			else
			{
				cell = list[index];
			}
		}
		if (cell != null)
		{
			Crater crater = Object.Instantiate<Crater>(this.craterPre, cell.ObjectBase);
			cell.HardCoverEntirely();
		}
		Debug.Log("Its builtd?");
	}

	// Token: 0x0400005C RID: 92
	public Crater craterPre;
}
