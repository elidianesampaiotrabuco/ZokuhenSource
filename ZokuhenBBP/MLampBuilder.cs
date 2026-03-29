using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class MLampBuilder : StructureBuilder
{
	// Token: 0x060000B8 RID: 184 RVA: 0x00007CD4 File Offset: 0x00005ED4
	public override void Generate(LevelGenerator lg, Random rng)
	{
		base.Generate(lg, rng);
		RoomController roomController = lg.Ec.rooms[rng.Next(lg.Ec.rooms.Count)];
		List<Cell> list = new List<Cell>();
		list = roomController.GetTilesOfShape(4, false);
		Debug.Log(string.Format("{0} potentital tiles for lamp, attempting to build now...", list.Count));
		while (list.Count == 0)
		{
			Debug.Log("No corners, restart");
			roomController = lg.Ec.rooms[rng.Next(lg.Ec.rooms.Count)];
			list = roomController.GetTilesOfShape(4, false);
		}
		if (list.Count > 0)
		{
			Debug.Log("ok we good");
			Cell cell = list[rng.Next(list.Count)];
			if (cell != null)
			{
				MysteryLamp mysteryLamp = Object.Instantiate<MysteryLamp>(this.lampPre, cell.ObjectBase);
				mysteryLamp.transform.position = cell.CenterWorldPosition;
				mysteryLamp.AssignValue(this.ec);
				cell.HardCoverEntirely();
				Debug.Log("Lamps done");
			}
		}
	}

	// Token: 0x0400007D RID: 125
	public MysteryLamp lampPre;
}
