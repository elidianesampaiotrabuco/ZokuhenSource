using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class TpDoorBuilder : StructureBuilder
{
	// Token: 0x06000135 RID: 309 RVA: 0x00009E84 File Offset: 0x00008084
	public override void PostOpenCalcGenerate(LevelGenerator lg, Random rng)
	{
		base.PostOpenCalcGenerate(lg, rng);
		List<Cell> list = new List<Cell>();
		RoomController mainHall = lg.Ec.mainHall;
		list = mainHall.GetTilesOfShape(2, false);
		list.AddRange(mainHall.GetTilesOfShape(4, false));
		list.AddRange(mainHall.GetTilesOfShape(8, false));
		for (int i = 0; i < list.Count; i++)
		{
			if (this.ec.TrapCheck(list[i]))
			{
				list.RemoveAt(i);
				i--;
			}
		}
		Debug.Log("BALL SACK");
		Cell cell = null;
		Cell cell2 = null;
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
		TeleportationalDoor teleportationalDoor = null;
		Debug.Log("BALL SACK, cell is found");
		if (cell != null)
		{
			teleportationalDoor = Object.Instantiate<TeleportationalDoor>(this.doorPre, cell.ObjectBase);
			teleportationalDoor.transform.position = cell.CenterWorldPosition;
			teleportationalDoor.Setup(cell, this.ec, rng);
			cell.HardCoverEntirely();
		}
		while (list.Count > 0 && cell2 == null)
		{
			int index = rng.Next(0, list.Count);
			if (list[index].HasAnyHardCoverage || this.ec.TrapCheck(list[index]))
			{
				list.RemoveAt(index);
			}
			else
			{
				cell2 = list[index];
			}
		}
		if (cell2 != null)
		{
			TeleportationalDoor teleportationalDoor2 = Object.Instantiate<TeleportationalDoor>(this.doorPre, cell2.ObjectBase);
			teleportationalDoor2.transform.position = cell2.CenterWorldPosition;
			teleportationalDoor2.Setup(cell2, this.ec, rng);
			teleportationalDoor.outputDoor = teleportationalDoor2;
			teleportationalDoor2.outputDoor = teleportationalDoor;
			cell2.HardCoverEntirely();
		}
		Debug.Log("Its builtd, teleport?");
	}

	// Token: 0x040000B6 RID: 182
	public TeleportationalDoor doorPre;
}
