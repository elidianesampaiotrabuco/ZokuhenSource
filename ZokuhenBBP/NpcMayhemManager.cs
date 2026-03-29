using System;
using UnityEngine;
using ZokuhenModpack;

// Token: 0x02000053 RID: 83
public class NpcMayhemManager : MonoBehaviour
{
	// Token: 0x06000137 RID: 311 RVA: 0x0000A0D4 File Offset: 0x000082D4
	protected void Update()
	{
		this.timery -= this.ec.EnvironmentTimeScale * Time.deltaTime;
		if (this.timery <= 0f)
		{
			this.SpawnNPC();
			this.GenerateNewTimer();
		}
	}

	// Token: 0x06000138 RID: 312 RVA: 0x0000A124 File Offset: 0x00008324
	private void SpawnNPC()
	{
		this.ec.SpawnNPC(this.ec.npcsToSpawn[Random.Range(0, this.ec.npcsToSpawn.Count)], this.ec.npcSpawnTile[Random.Range(0, this.ec.npcSpawnTile.Length)].position);
		Singleton<CoreGameManager>.Instance.audMan.PlaySingle(EmptyClass.modInstance.plugin.Get<SoundObject>("Spawn Sound"));
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0000A1AC File Offset: 0x000083AC
	private void GenerateNewTimer()
	{
		float num = Random.Range(1f, 15f);
		float num2 = (float)(this.baseGameManager.FoundNotebooks + 1) * 2f;
		this.timery = num / num2;
	}

	// Token: 0x040000B7 RID: 183
	public BaseGameManager baseGameManager;

	// Token: 0x040000B8 RID: 184
	private float timery = 10f;

	// Token: 0x040000B9 RID: 185
	public EnvironmentController ec;
}
