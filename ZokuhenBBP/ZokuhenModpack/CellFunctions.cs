using System;

namespace ZokuhenModpack
{
	// Token: 0x02000032 RID: 50
	public class CellFunctions
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x000083D8 File Offset: 0x000065D8
		public static void CountConsecutiveHallTiles(EnvironmentController ec, IntVector2 startPos, Direction dir, out int length, out IntVector2 end)
		{
			Cell cell = ec.CellFromPosition(startPos);
			length = 0;
			end = cell.position;
			while (!cell.Null && !Directions.ContainsDirection(cell.NavBin, dir))
			{
				Cell cell2 = ec.CellFromPosition(cell.position + Directions.ToIntVector2(dir));
				if (cell2.room.category == 1)
				{
					cell = cell2;
					length++;
					end = cell.position;
				}
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00008468 File Offset: 0x00006668
		public static void FurthestHallTileInDir(EnvironmentController ec, IntVector2 startPos, Direction dir, out IntVector2 end)
		{
			end = startPos;
			int num;
			CellFunctions.CountConsecutiveHallTiles(ec, startPos, dir, out num, out end);
		}
	}
}
