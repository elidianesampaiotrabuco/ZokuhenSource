using System;
using System.Collections;
using System.Collections.Generic;
using Gemu.Animation;
using MTM101BaldAPI;
using UnityEngine;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200001B RID: 27
	public class Megan : CustomNPC, IEntityTrigger
	{
		// Token: 0x0600006E RID: 110 RVA: 0x000064E0 File Offset: 0x000046E0
		private IEnumerator chipAnimation()
		{
			yield return new WaitForSecondsNPCTimescale(this, 3f);
			base.StartAnimation(new GAnimation_Looped("eat", this, 12f, 2));
			base.PlayAudio("Eat");
			yield return new WaitForSecondsNPCTimescale(this, 4.5f);
			base.ResetAnimaton("idle");
			this.behaviorStateMachine.ChangeState(new Megan_Wandering(this));
			yield break;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006500 File Offset: 0x00004700
		public override void Initialize()
		{
			base.Initialize();
			MeganField component = new GameObject("Megan Force Field", new Type[]
			{
				typeof(MeganField)
			}).GetComponent<MeganField>();
			component.transform.SetParent(base.transform);
			component.transform.position = base.transform.position;
			component.megan = this;
			component.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
			this.behaviorStateMachine.ChangeState(new Megan_Wandering(this));
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006594 File Offset: 0x00004794
		public void MagnetMode()
		{
			for (int i = 0; i < this.entities.Count; i++)
			{
				if (this.entities[i] == null)
				{
					this.entities.RemoveAt(i);
					this.moveMods.RemoveAt(i);
					i--;
				}
				else
				{
					this._distance = Vector3.Distance(base.transform.position, this.entities[i].transform.position);
					this.ray = new Ray(this.entities[i].transform.position, base.transform.position - this.entities[i].transform.position);
					this.hits = Physics.RaycastAll(this.ray, this._distance, base.gameObject.layer, 1);
					this.hitTransforms.Clear();
					this._obstacleHit = false;
					if (this.hits.Length != 0)
					{
						this._obstacleHit = true;
					}
					if (!this._obstacleHit)
					{
						this._direction = base.transform.position + base.transform.forward * this.centerForceOffset - this.entities[i].transform.position;
						this._direction.y = 0f;
						this._distance = Vector3.Distance(base.transform.position + base.transform.forward * this.centerForceOffset + Vector3.up * 5f, this.entities[i].transform.position);
						this._force = Mathf.Min(this._force + 2.8f * this.ec.NpcTimeScale * Time.deltaTime, this.maxForce);
						this.moveMods[i].movementAddend = this._direction.normalized * this._force;
					}
					else
					{
						this.moveMods[i].movementAddend = Vector3.zero;
					}
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000067F8 File Offset: 0x000049F8
		public void ClearMoveMods()
		{
			foreach (Entity entity in this.entities)
			{
				ActivityModifier component = entity.GetComponent<ActivityModifier>();
				foreach (MovementModifier item in this.moveMods)
				{
					component.moveMods.Remove(item);
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000068A8 File Offset: 0x00004AA8
		public override void Despawn()
		{
			this.ClearMoveMods();
			base.Despawn();
		}

		// Token: 0x0400004A RID: 74
		public List<Entity> entities = new List<Entity>();

		// Token: 0x0400004B RID: 75
		public List<MovementModifier> moveMods = new List<MovementModifier>();

		// Token: 0x0400004C RID: 76
		public List<Transform> hitTransforms = new List<Transform>();

		// Token: 0x0400004D RID: 77
		public float _distance;

		// Token: 0x0400004E RID: 78
		public Vector3 _direction;

		// Token: 0x0400004F RID: 79
		private float centerForceOffset = 1f;

		// Token: 0x04000050 RID: 80
		private float maxForce = 6f;

		// Token: 0x04000051 RID: 81
		private float _force = 0f;

		// Token: 0x04000052 RID: 82
		private RaycastHit[] hits;

		// Token: 0x04000053 RID: 83
		private Ray ray;

		// Token: 0x04000054 RID: 84
		private bool _obstacleHit = false;

		// Token: 0x04000055 RID: 85
		public SphereCollider magnetRadius;
	}
}
