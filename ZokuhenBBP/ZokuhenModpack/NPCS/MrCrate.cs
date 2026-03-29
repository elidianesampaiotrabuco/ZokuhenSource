using System;
using Gemu;
using MTM101BaldAPI;
using UnityEngine;
using Zokuhen.CustomItems;

namespace ZokuhenModpack.NPCS
{
	// Token: 0x02000004 RID: 4
	public class MrCrate : CustomNPC
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000044AC File Offset: 0x000026AC
		public void SetupPrefab()
		{
			this.hotspot = new GameObject("Hotshpot", new Type[]
			{
				typeof(SphereCollider),
				typeof(MrCrateItemhotspot),
				typeof(Rigidbody)
			}).GetComponent<MrCrateItemhotspot>();
			this.hotspot.GetComponent<SphereCollider>().radius = 5f;
			this.hotspot.GetComponent<SphereCollider>().isTrigger = true;
			this.hotspot.transform.SetParent(base.transform);
			this.hotspot.transform.position = base.transform.position;
			this.hotspot.GetComponent<Rigidbody>().constraints = 126;
			this.hotspot.GetComponent<Rigidbody>().useGravity = false;
			this.hotspot.crate = this;
			this.audEncounter = ObjectFunctions.CreateSound("NPCs/mc_encounter", EmptyClass.modInstance.mod.audioPath, new SoundMetadata(0, GemuExtensions.from255(default(Color), 185f, 122f, 87f)), "Mc_Encounter", "wav", true);
			this.audReceive = ObjectFunctions.CreateSoundArray("NPCs/mc_thank", EmptyClass.modInstance.mod.audioPath, 3, new SoundMetadata(0, GemuExtensions.from255(default(Color), 185f, 122f, 87f)), "Mc_Receive", "wav", true);
			this.audLeave = ObjectFunctions.CreateSoundArray("NPCs/mc_leave", EmptyClass.modInstance.mod.audioPath, 3, new SoundMetadata(0, GemuExtensions.from255(default(Color), 185f, 122f, 87f)), "Mc_Leave", "wav", true);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004673 File Offset: 0x00002873
		public override void Initialize()
		{
			base.Initialize();
			this.home = base.transform.position;
			this.audMan = base.GetComponent<PropagatedAudioManager>();
			this.behaviorStateMachine.ChangeState(new MrCrate_Idle(this));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000046AC File Offset: 0x000028AC
		protected override void VirtualUpdate()
		{
			base.VirtualUpdate();
			if (this.audMan.AnyAudioIsPlaying)
			{
				if (this.spriteRenderer[0].sprite != this.bank.GetSprite("talk1"))
				{
					base.UpdateSprite("talk1");
				}
			}
			else if (this.spriteRenderer[0].sprite != this.bank.GetSprite("idle"))
			{
				base.UpdateSprite("idle");
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004744 File Offset: 0x00002944
		public void CrateReceive(int naaaaaa)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(naaaaaa);
			ItemManager itm = player.itm;
			Items fromExtendedName = EnumExtensions.GetFromExtendedName<Items>("Crate");
			ItemObject itemObject = itm.items[itm.selectedItem];
			if (itemObject.itemType == fromExtendedName)
			{
				WeightedItemObject[] lootTable = itemObject.item.GetComponent<ITM_Crate>().lootTable;
				itm.SetItem(WeightedSelection<ItemObject>.RandomSelection(lootTable), itm.selectedItem);
				this.audMan.PlayRandomAudio(this.audReceive);
			}
		}

		// Token: 0x04000015 RID: 21
		public MrCrateItemhotspot hotspot;

		// Token: 0x04000016 RID: 22
		public SoundObject[] audReceive;

		// Token: 0x04000017 RID: 23
		public SoundObject audEncounter;

		// Token: 0x04000018 RID: 24
		public SoundObject[] audLeave;

		// Token: 0x04000019 RID: 25
		private Vector3 home = Vector3.zero;
	}
}
