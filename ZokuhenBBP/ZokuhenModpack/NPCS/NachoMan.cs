using System;
using System.Collections;
using Gemu;
using MTM101BaldAPI.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x0200003E RID: 62
	public class NachoMan : CustomNPC, IEntityTrigger
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00008DB0 File Offset: 0x00006FB0
		public override void Initialize()
		{
			base.Initialize();
			this.navigator.SetSpeed(18f);
			if (this.sourOverlay != null)
			{
				this.sourOverlay.SetActive(false);
			}
			this.sourDirection = ((new Random().Next(2) == 1) ? 1 : 3);
			this.behaviorStateMachine.ChangeState(new NachoMan_Wander(this));
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00008E24 File Offset: 0x00007024
		public void SetupPrefab()
		{
			this.hotspots = new GameObject("Hotspots");
			this.hotspots.transform.SetParent(base.transform);
			this.hotspots.transform.localPosition = default(Vector3);
			SphereCollider component = new GameObject("Hotspot L", new Type[]
			{
				typeof(SphereCollider),
				typeof(Rigidbody),
				typeof(Nacho_PacketHotSpot)
			}).GetComponent<SphereCollider>();
			component.radius = 1f;
			component.isTrigger = true;
			component.transform.SetParent(this.hotspots.transform);
			component.transform.localPosition = new Vector3(-2.837f, -1.011f, 0f);
			component.GetComponent<Rigidbody>().constraints = 126;
			component.GetComponent<Nacho_PacketHotSpot>().nachoMan = this;
			component.GetComponent<Nacho_PacketHotSpot>().dir = 1;
			SphereCollider component2 = new GameObject("Hotspot R", new Type[]
			{
				typeof(SphereCollider),
				typeof(Rigidbody),
				typeof(Nacho_PacketHotSpot)
			}).GetComponent<SphereCollider>();
			component2.radius = 1f;
			component2.isTrigger = true;
			component2.transform.SetParent(this.hotspots.transform);
			component2.transform.localPosition = new Vector3(-2.88f, -1f, 0f);
			component2.GetComponent<Rigidbody>().constraints = 126;
			component2.GetComponent<Nacho_PacketHotSpot>().nachoMan = this;
			component2.GetComponent<Nacho_PacketHotSpot>().dir = 3;
			Canvas canvas = DoodooFunctions.CreateCanvas("Balls", 640f, 480f);
			if (canvas != null)
			{
				canvas.worldCamera = ObjectFunctions.FindResourceOfName<Camera>("UICamera", EmptyClass.modInstance.plugin);
				canvas.renderMode = 1;
				canvas.transform.SetParent(base.transform);
				Debug.Log("NACHO'S CANVAS STATUS: IDFK ASK A WIZARD!");
				Image image = UIHelpers.CreateImage(ObjectFunctions.CreateSprite("NPCs/Nacho Man/SplatOverlay", EmptyClass.modInstance.mod.imagePath), canvas.transform, Vector3.zero, true);
			}
			this.sourOverlay = canvas.gameObject;
			this.sourOverlay.SetActive(false);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000908C File Offset: 0x0000728C
		public void HotspotSelected(Direction dir, int playuer)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(playuer);
			if (dir == this.sourDirection)
			{
				player.Am.moveMods.Add(this.sourModifier);
				this.sourOverlay.SetActive(true);
				base.StartCoroutine(this.DeactivateOverlay(player));
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000091C8 File Offset: 0x000073C8
		private IEnumerator DeactivateOverlay(PlayerManager pm)
		{
			yield return new WaitForSeconds(15f);
			pm.Am.moveMods.Remove(this.sourModifier);
			this.sourOverlay.SetActive(false);
			yield break;
		}

		// Token: 0x0400009E RID: 158
		public GameObject sourOverlay;

		// Token: 0x0400009F RID: 159
		public Entity packet;

		// Token: 0x040000A0 RID: 160
		public MovementModifier sourModifier = new MovementModifier(Vector3.zero, 0.3f);

		// Token: 0x040000A1 RID: 161
		private Direction sourDirection;

		// Token: 0x040000A2 RID: 162
		public GameObject hotspots;
	}
}
