using System;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class TPDoorNPC : MonoBehaviour, IEntityTrigger
{
	// Token: 0x06000131 RID: 305 RVA: 0x00009DE0 File Offset: 0x00007FE0
	public void EntityTriggerEnter(Collider other)
	{
		DebugMenu.LogEvent("Detected");
		DebugMenu.LogEvent("FOUND TRIG " + other.name);
		if (other.isTrigger && other.CompareTag("NPC"))
		{
			if (Random.Range(0, 3) == 1)
			{
				other.transform.position = this.ec.CellFromPosition(this.door.outputDoor.transform.position).CenterWorldPosition;
			}
		}
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00009E73 File Offset: 0x00008073
	public void EntityTriggerStay(Collider other)
	{
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00009E76 File Offset: 0x00008076
	public void EntityTriggerExit(Collider other)
	{
	}

	// Token: 0x040000B4 RID: 180
	public TeleportationalDoor door;

	// Token: 0x040000B5 RID: 181
	public EnvironmentController ec;
}
