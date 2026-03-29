using System;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200001C RID: 28
	public class MeganField : MonoBehaviour
	{
		// Token: 0x06000074 RID: 116 RVA: 0x0000691C File Offset: 0x00004B1C
		private void Start()
		{
			base.gameObject.AddComponent<SphereCollider>();
			SphereCollider component = base.gameObject.GetComponent<SphereCollider>();
			component.radius = 30f;
			component.isTrigger = true;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00006958 File Offset: 0x00004B58
		private void OnTriggerEnter(Collider other)
		{
			Entity component = other.GetComponent<Entity>();
			if (component != null)
			{
				this.megan.entities.Add(component);
				MovementModifier movementModifier = new MovementModifier(Vector3.zero, 1f);
				movementModifier.ignoreAirborne = true;
				this.megan.moveMods.Add(movementModifier);
				component.ExternalActivity.moveMods.Add(movementModifier);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000069CC File Offset: 0x00004BCC
		private void OnTriggerExit(Collider other)
		{
			Entity component = other.GetComponent<Entity>();
			if (component != null)
			{
				for (int i = 0; i < this.megan.entities.Count; i++)
				{
					if (component == this.megan.entities[i])
					{
						this.megan.entities.RemoveAt(i);
						component.ExternalActivity.moveMods.Remove(this.megan.moveMods[i]);
						this.megan.moveMods.RemoveAt(i);
						break;
					}
				}
			}
		}

		// Token: 0x04000056 RID: 86
		public Megan megan;
	}
}
