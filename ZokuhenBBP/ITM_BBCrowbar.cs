using System;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class ITM_BBCrowbar : Item
{
	// Token: 0x0600014B RID: 331 RVA: 0x0000A520 File Offset: 0x00008720
	public override bool Use(PlayerManager pm)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(pm.transform.position, pm.transform.forward), ref raycastHit, 5f))
		{
			if (raycastHit.collider.GetComponent<Entity>() != null)
			{
				raycastHit.collider.GetComponent<Entity>().AddForce(new Force(raycastHit.transform.position - pm.transform.position, 10f, -5f));
			}
		}
		return false;
	}
}
