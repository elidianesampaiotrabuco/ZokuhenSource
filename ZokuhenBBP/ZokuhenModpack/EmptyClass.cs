using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using Gemu;
using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.Registers;
using UnityEngine;
using Zokuhen.CustomItems;
using ZokuhenModpack.NPCS;

namespace ZokuhenModpack
{
	// Token: 0x02000002 RID: 2
	[BepInDependency("mtm101.rulerp.bbplus.baldidevapi", 1)]
	[BepInPlugin("dee4.games.baldiplus.zokuhenmod", "Zokuhen ModPack", "0.2.0")]
	public class EmptyClass : BaseUnityPlugin
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		private void Awake()
		{
			this.expirementalMode = base.Config.Bind<bool>("Expiremental Settings", "Enable WIP Content", false, "Enables any and all W.I.P Content, Ranging from Unfinished NPCs, Items, Strucutres, and more, if you wanna expirence a lot of upcoming content at a earlier implementation stage then this option is for you.");
			this.increasedWeights = base.Config.Bind<bool>("Expiremental Settings", "Increase content weights", false, "Multiplies all content weights by 10, dosen't apply to item loot tables, if you have a ton of unnessecary mods installed and wanna expirence ZMP content the most, then enable this.");
			this.enabledNPCs.Add("Plasma Copter", base.Config.Bind<bool>("NPC Settings", "Enable Plasma Copter", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Aaron", base.Config.Bind<bool>("NPC Settings", "Enable Aaron", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Terrence", base.Config.Bind<bool>("NPC Settings", "Enable Terrence", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Sploingy", base.Config.Bind<bool>("NPC Settings", "Enable Sploingy", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Megan", base.Config.Bind<bool>("NPC Settings", "Enable Megan", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Scintilla", base.Config.Bind<bool>("NPC Settings", "Enable Scintilla", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Blooper", base.Config.Bind<bool>("NPC Settings", "Enable Blooper", true, "Self-Explainitory"));
			this.enabledNPCs.Add("Scribl", base.Config.Bind<bool>("NPC Settings", "Enable Scribl", true, "Self-Explainitory"));
			Harmony harmony = new Harmony("dee4.games.baldiplus.zokuhenmod");
			HarmonyExtensions.PatchAllConditionals(harmony);
			this.plugin = new AssetManager();
			this.mod = new ModContents();
			this.mod.imagePath = Path.Combine(AssetLoader.GetModPath(this), "Textures");
			this.mod.audioPath = Path.Combine(AssetLoader.GetModPath(this), "Audio");
			AssetLoader.LocalizationFromMod(this);
			this.plugin.Add<Sprite>("Placeholder", ObjectFunctions.CreateSprite("PlaceholderSilly", this.mod.imagePath, 0.5f, 32f));
			LoadingEvents.RegisterOnLoadingScreenStart(base.Info, this.OnLoad());
			GeneratorManagement.Register(this, 2, new Action<string, int, SceneObject>(this.BenerationFuck));
			EmptyClass.modInstance = this;
			Debug.Log("You are now playing Zokuhen Modpack by dee4, enjoy!");
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000024EC File Offset: 0x000006EC
		private IEnumerator OnLoad()
		{
			yield return 3;
			yield return "Creating Hall Textures";
			this.TextureSpecial();
			Debug.Log("Hall Textures Assembled");
			yield return "Creating Posters";
			this.PosterSpecial();
			Debug.Log("Poster Textures Assembled");
			yield return "Creating Entities";
			this.ConstructEntities();
			Debug.Log("Entities Made");
			yield return "Creating Structures";
			this.BuildStructures();
			Debug.Log("Structures Made");
			yield return "Creating Items";
			this.ItemFactory();
			Debug.Log("Items are here");
			yield return "Creating NPCs...";
			this.ForgeNPCS();
			Debug.Log("NPC's too!");
			yield break;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000250C File Offset: 0x0000070C
		private void BuildStructures()
		{
			string str = Path.Combine(AssetLoader.GetModPath(this), "LootTabels");
			ExplosiveSign component = new GameObject("Explosive Sign", new Type[]
			{
				typeof(ExplosiveSign)
			}).GetComponent<ExplosiveSign>();
			component.SetupPrefab();
			Extensions.ConvertToPrefab(component.gameObject, true);
			SignBuilder component2 = new GameObject("Explosive Sign Builder", new Type[]
			{
				typeof(SignBuilder)
			}).GetComponent<SignBuilder>();
			component2.signPre = component;
			Extensions.ConvertToPrefab(component2.gameObject, true);
			MysteryLamp component3 = new GameObject("Mystery Lamp", new Type[]
			{
				typeof(MysteryLamp)
			}).GetComponent<MysteryLamp>();
			component3.SetupPrefab();
			component3.lootTabel = ItemFunctions.parseItemTable(File.ReadAllText(str + "/lamp.json"), this.plugin).ToArray();
			Extensions.ConvertToPrefab(component3.gameObject, true);
			MLampBuilder component4 = new GameObject("Mystery Lamp Builder", new Type[]
			{
				typeof(MLampBuilder)
			}).GetComponent<MLampBuilder>();
			component4.lampPre = component3;
			Extensions.ConvertToPrefab(component4.gameObject, true);
			StructureWithParameters value = ObjectFunctions.CreateStructureParameter(component4, ObjectFunctions.CreateParameters(new WeightedGameObject[0], new float[0], new IntVector2[0]));
			StructureWithParameters selection = ObjectFunctions.CreateStructureParameter(component2, ObjectFunctions.CreateParameters(new WeightedGameObject[0], new float[0], new IntVector2[0]));
			this.forcedBuild.Add("Mystery Lamp", value);
			this.parsnip.Add("Explosive Sign", new WeightedStructureWithParameters
			{
				selection = selection,
				weight = 70 * this.multiplyEquation
			});
			TeleportationalDoor component5 = new GameObject("Teleportation Door", new Type[]
			{
				typeof(TeleportationalDoor),
				typeof(SphereCollider),
				typeof(Rigidbody)
			}).GetComponent<TeleportationalDoor>();
			component5.SetupPrefab();
			Extensions.ConvertToPrefab(component5.gameObject, true);
			TpDoorBuilder component6 = new GameObject("Teleportation Door Builder", new Type[]
			{
				typeof(TpDoorBuilder)
			}).GetComponent<TpDoorBuilder>();
			component6.doorPre = component5;
			Extensions.ConvertToPrefab(component6.gameObject, true);
			StructureWithParameters selection2 = ObjectFunctions.CreateStructureParameter(component6, ObjectFunctions.CreateParameters(new WeightedGameObject[0], new float[0], new IntVector2[0]));
			this.parsnip.Add("Teleporter Door", new WeightedStructureWithParameters
			{
				selection = selection2,
				weight = 68 * this.multiplyEquation
			});
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000027B8 File Offset: 0x000009B8
		public int multiplyEquation
		{
			get
			{
				int result;
				if (this.increasedWeights.Value)
				{
					result = 10;
				}
				else
				{
					result = 1;
				}
				return result;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027E4 File Offset: 0x000009E4
		private void ConstructEntities()
		{
			EntityBuilder entityBuilder = new EntityBuilder().SetName("Fireball").AddDefaultRenderBaseFunction(ObjectFunctions.CreateSprite("NPCs/Plasma Copter/Fireball", this.mod.imagePath, 0.5f, 28f)).AddTrigger(4f).SetBaseRadius(2f);
			LayerMask layerCollisionMask = default(LayerMask);
			layerCollisionMask.value = 2113541;
			Entity entity = entityBuilder.SetLayerCollisionMask(layerCollisionMask).Build();
			entity.SetHeight(2f);
			entity.SetTrigger(true);
			entity.gameObject.AddComponent<Fireball>();
			entity.gameObject.GetComponent<Fireball>().SetupAudio();
			Extensions.ConvertToPrefab(entity.gameObject, true);
			this.plugin.Add<Fireball>("Fireball Entity", entity.GetComponent<Fireball>());
			EntityBuilder entityBuilder2 = new EntityBuilder().SetName("Grenade_Entity").AddDefaultRenderBaseFunction(ObjectFunctions.CreateSprite("Items/Grenade_Throw", this.mod.imagePath, 0.5f, 32f)).AddTrigger(2f).SetBaseRadius(2f);
			LayerMask layerCollisionMask2 = default(LayerMask);
			layerCollisionMask2.value = 2113541;
			Entity entity2 = entityBuilder2.SetLayerCollisionMask(layerCollisionMask2).Build();
			entity2.SetTrigger(true);
			entity2.SetHeight(4f);
			entity2.gameObject.AddComponent<ITM_Grenade>();
			entity2.gameObject.GetComponent<ITM_Grenade>().SetupPrefab(entity2);
			Extensions.ConvertToPrefab(entity2.gameObject, true);
			this.plugin.Add<ITM_Grenade>("Grenade Entity", entity2.GetComponent<ITM_Grenade>());
			Entity entity3 = new EntityBuilder().SetName("C4_Entity").AddDefaultRenderBaseFunction(this.plugin.Get<Sprite>("Placeholder")).Build();
			entity3.SetGrounded(true);
			entity3.SetHeight(2f);
			this.plugin.Add<Entity>("C4 Entity", entity3);
			EntityBuilder entityBuilder3 = new EntityBuilder().SetName("Minimoob_Entity").AddDefaultRenderBaseFunction(ObjectFunctions.CreateSprite("Items/MoobAk_Large", this.mod.imagePath, 0.5f, 24f)).AddTrigger(2f).SetBaseRadius(2f);
			LayerMask layerCollisionMask3 = default(LayerMask);
			layerCollisionMask3.value = 2113541;
			Entity entity4 = entityBuilder3.SetLayerCollisionMask(layerCollisionMask3).Build();
			entity4.SetTrigger(true);
			entity4.SetHeight(4f);
			entity4.gameObject.AddComponent<ITM_Impuse>();
			entity4.gameObject.GetComponent<ITM_Impuse>().SetupPrefab(entity4);
			Extensions.ConvertToPrefab(entity4.gameObject, true);
			this.plugin.Add<ITM_Impuse>("Minimoob Entity", entity4.GetComponent<ITM_Impuse>());
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002A80 File Offset: 0x00000C80
		private void ItemFactory()
		{
			string str = Path.Combine(AssetLoader.GetModPath(this), "LootTabels");
			Items @enum = EnumExtensions.ExtendEnum<Items>("Crate");
			ItemObject itemObject = new ItemBuilder(base.Info).SetItemComponent<ITM_Crate>().SetEnum(@enum).SetGeneratorCost(40).SetMeta(0, new string[]
			{
				"Crate"
			}).SetNameAndDescription("ITM_CrateRed", "Desc_CrateRed").SetShopPrice(400).SetSprites(ObjectFunctions.CreateSprite("Items/Crates/C_Red_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Crates/C_Red_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			itemObject.item.GetComponent<ITM_Crate>().lootTable = ItemFunctions.parseItemTable(File.ReadAllText(str + "/crate_red.json"), this.plugin).ToArray();
			ItemObject itemObject2 = new ItemBuilder(base.Info).SetItemComponent<ITM_Crate>().SetEnum(@enum).SetGeneratorCost(60).SetMeta(0, new string[]
			{
				"Crate"
			}).SetNameAndDescription("ITM_CrateYellow", "Desc_CrateYellow").SetShopPrice(600).SetSprites(ObjectFunctions.CreateSprite("Items/Crates/C_Yellow_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Crates/C_Yellow_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			itemObject2.item.GetComponent<ITM_Crate>().lootTable = ItemFunctions.parseItemTable(File.ReadAllText(str + "/crate_yellow.json"), this.plugin).ToArray();
			ItemObject itemObject3 = new ItemBuilder(base.Info).SetItemComponent<ITM_Crate>().SetEnum(@enum).SetGeneratorCost(56).SetMeta(0, new string[]
			{
				"Crate"
			}).SetNameAndDescription("ITM_CrateGreen", "Desc_CrateGreen").SetShopPrice(550).SetSprites(ObjectFunctions.CreateSprite("Items/Crates/C_Green_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Crates/C_Green_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			itemObject3.item.GetComponent<ITM_Crate>().lootTable = ItemFunctions.parseItemTable(File.ReadAllText(str + "/crate_green.json"), this.plugin).ToArray();
			ItemObject itemObject4 = new ItemBuilder(base.Info).SetItemComponent<ITM_Crate>().SetEnum(@enum).SetGeneratorCost(80).SetMeta(0, new string[]
			{
				"Crate"
			}).SetNameAndDescription("ITM_CrateBlue", "Desc_CrateBlue").SetShopPrice(900).SetSprites(ObjectFunctions.CreateSprite("Items/Crates/C_Blue_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Crates/C_Blue_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			itemObject4.item.GetComponent<ITM_Crate>().lootTable = ItemFunctions.parseItemTable(File.ReadAllText(str + "/crate_blue.json"), this.plugin).ToArray();
			ItemObject itemObject5 = new ItemBuilder(base.Info).SetEnum(EnumExtensions.ExtendEnum<Items>("Grenade")).SetGeneratorCost(50).SetMeta(0, new string[]
			{
				"Grenade"
			}).SetNameAndDescription("ITM_Grenade", "Desc_Grenade").SetShopPrice(650).SetSprites(ObjectFunctions.CreateSprite("Items/Grenade_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Grenade_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			itemObject5.item = this.plugin.Get<ITM_Grenade>("Grenade Entity");
			ItemObject selection = new ItemBuilder(base.Info).SetEnum(EnumExtensions.ExtendEnum<Items>("BBCrowbar")).SetGeneratorCost(56).SetMeta(0, new string[]
			{
				"Billbert's Crowbar"
			}).SetNameAndDescription("ITM_Crowbar", "Desc_Crowbar").SetShopPrice(700).SetSprites(ObjectFunctions.CreateSprite("Items/Crowbar_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Crowbar_Large", this.mod.imagePath, 0.5f, 32f)).SetItemComponent<ITM_BBCrowbar>().Build();
			ItemObject itemObject6 = new ItemBuilder(base.Info).SetEnum(EnumExtensions.ExtendEnum<Items>("MiniMoob")).SetGeneratorCost(45).SetMeta(0, new string[]
			{
				"Minimoob"
			}).SetNameAndDescription("ITM_Moob", "Desc_Moob").SetShopPrice(550).SetSprites(ObjectFunctions.CreateSprite("Items/MoobAk_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/MoobAk_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			itemObject6.item = this.plugin.Get<ITM_Impuse>("Minimoob Entity");
			ItemObject selection2 = new ItemBuilder(base.Info).SetEnum(EnumExtensions.ExtendEnum<Items>("Chip")).SetGeneratorCost(50).SetMeta(0, new string[]
			{
				"Energized Chip"
			}).SetNameAndDescription("ITM_Chip", "Desc_Chip").SetShopPrice(400).SetSprites(ObjectFunctions.CreateSprite("Items/Chip_Small", this.mod.imagePath, 0.5f, 32f), ObjectFunctions.CreateSprite("Items/Chip_Large", this.mod.imagePath, 0.5f, 32f)).Build();
			this.mod.newItems.Add("Red Crate", new WeightedItemObject
			{
				selection = itemObject,
				weight = 80 * this.multiplyEquation
			});
			this.mod.newItems.Add("Yellow Crate", new WeightedItemObject
			{
				selection = itemObject2,
				weight = 59 * this.multiplyEquation
			});
			this.mod.newItems.Add("Green Crate", new WeightedItemObject
			{
				selection = itemObject3,
				weight = 64 * this.multiplyEquation
			});
			this.mod.newItems.Add("Blue Crate", new WeightedItemObject
			{
				selection = itemObject4,
				weight = 20 * this.multiplyEquation
			});
			this.mod.newItems.Add("Grenade", new WeightedItemObject
			{
				selection = itemObject5,
				weight = 69 * this.multiplyEquation
			});
			this.mod.newItems.Add("Crowbar", new WeightedItemObject
			{
				selection = selection,
				weight = 60 * this.multiplyEquation
			});
			this.mod.newItems.Add("Minimoob", new WeightedItemObject
			{
				selection = itemObject6,
				weight = 60 * this.multiplyEquation
			});
			this.mod.newItems.Add("Energized Chip", new WeightedItemObject
			{
				selection = selection2,
				weight = 64 * this.multiplyEquation
			});
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00003234 File Offset: 0x00001434
		private void ForgeNPCS()
		{
			string str = Path.Combine(AssetLoader.GetModPath(this), "NPCData");
			string str2 = Path.Combine(AssetLoader.GetModPath(this), "LootTabels");
			Plasma plasma = (Plasma)ObjectFunctions.CreateBasicNPC<Plasma>(str + "/plasma.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			plasma.sprites = ObjectFunctions.GenerateAtlas("/NPCs/Plasma Copter/PlasmaCopter", this.mod.imagePath, 2, 4, 0.45f, 26f);
			plasma.fireball = this.plugin.Get<Fireball>("Fireball Entity");
			plasma.SetupPrefab();
			this.mod.newNpcs.Add("Plasma Copter", new WeightedNPC
			{
				selection = plasma,
				weight = 64 * this.multiplyEquation
			});
			Aaron aaron = (Aaron)ObjectFunctions.CreateBasicNPC<Aaron>(str + "/aaron.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			aaron.sprites = ObjectFunctions.GenerateAtlas("/NPCs/Aaron/Gegagedo", this.mod.imagePath, 2, 4, 0.45f, 27f);
			aaron.spriteRenderer[0].sprite = ObjectFunctions.CreateSprite("NPCs/Aaron/Aaron_Editor", this.mod.imagePath, 0.47f, 28f);
			aaron.idleAudio = ObjectFunctions.CreateSoundArray("NPCs/arn_idle", this.mod.audioPath, 3, this.genericMeta, "Arn_Idle", "ogg", true);
			aaron.donatedAudio = ObjectFunctions.CreateSoundArray("NPCs/arn_thank", this.mod.audioPath, 3, this.genericMeta, "Arn_Thank", "ogg", true);
			aaron.lootTable = ItemFunctions.parseItemTable(File.ReadAllText(str2 + "/aaron.json"), this.plugin).ToArray();
			this.mod.newNpcs.Add("Aaron", new WeightedNPC
			{
				selection = aaron,
				weight = 87 * this.multiplyEquation
			});
			Sploingy sploingy = (Sploingy)ObjectFunctions.CreateCustomNPC<Sploingy>(str + "/sploingy.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			sploingy.SetupPrefab();
			this.mod.newNpcs.Add("Sploingy", new WeightedNPC
			{
				selection = sploingy,
				weight = 93 * this.multiplyEquation
			});
			BowlingNPC selection = (BowlingNPC)ObjectFunctions.CreateCustomNPC<BowlingNPC>(str + "/terrence.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			this.mod.newNpcs.Add("Terrence", new WeightedNPC
			{
				selection = selection,
				weight = 74 * this.multiplyEquation
			});
			Megan selection2 = (Megan)ObjectFunctions.CreateCustomNPC<Megan>(str + "/megan.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			this.mod.newNpcs.Add("Megan", new WeightedNPC
			{
				selection = selection2,
				weight = 76 * this.multiplyEquation
			});
			Scintilla scintilla = (Scintilla)ObjectFunctions.CreateCustomNPC<Scintilla>(str + "/scintilla.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			scintilla.SetupPrefab();
			this.mod.newNpcs.Add("Scintilla", new WeightedNPC
			{
				selection = scintilla,
				weight = 76 * this.multiplyEquation
			});
			Scribl scribl = (Scribl)ObjectFunctions.CreateCustomNPC<Scribl>(str + "/scribl.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			scribl.SetupPrefab();
			this.mod.newNpcs.Add("Scribl", new WeightedNPC
			{
				selection = scribl,
				weight = 76 * this.multiplyEquation
			});
			NachoMan nachoMan = (NachoMan)ObjectFunctions.CreateCustomNPC<NachoMan>(str + "/nacho-man.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			nachoMan.SetupPrefab();
			this.mod.newNpcs.Add("Nacho Man", new WeightedNPC
			{
				selection = nachoMan,
				weight = 76 * this.multiplyEquation
			});
			MrCrate mrCrate = (MrCrate)ObjectFunctions.CreateCustomNPC<MrCrate>(str + "/crate.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				2
			}, new WeightedRoomAsset[0]);
			mrCrate.SetupPrefab();
			this.mod.newNpcs.Add("Mr Crate", new WeightedNPC
			{
				selection = mrCrate,
				weight = 93 * this.multiplyEquation
			});
			Blooper blooper = (Blooper)ObjectFunctions.CreateCustomNPC<Blooper>(str + "/blooper.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				1
			}, new WeightedRoomAsset[0]);
			blooper.SetupPrefab();
			this.mod.newNpcs.Add("Blooper", new WeightedNPC
			{
				selection = blooper,
				weight = 75 * this.multiplyEquation
			});
			Glerp glerp = (Glerp)ObjectFunctions.CreateCustomNPC<Glerp>(str + "/nurse-glerp.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				2
			}, new WeightedRoomAsset[0]);
			glerp.SetupPrefab();
			this.mod.newNpcs.Add("Nurse Glerp", new WeightedNPC
			{
				selection = glerp,
				weight = 75 * this.multiplyEquation
			});
			Proxy proxy = (Proxy)ObjectFunctions.CreateCustomNPC<Proxy>(str + "/proxy.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				2,
				3,
				4
			}, new WeightedRoomAsset[0]);
			proxy.SetupPrefab();
			this.mod.newNpcs.Add("Proxy", new WeightedNPC
			{
				selection = proxy,
				weight = 30 * this.multiplyEquation
			});
			Homer selection3 = (Homer)ObjectFunctions.CreateCustomNPC<Homer>(str + "/homer.json", base.Info, this.mod, 54, new RoomCategory[]
			{
				2,
				3,
				4
			}, new WeightedRoomAsset[0]);
			this.mod.newNpcs.Add("Homer", new WeightedNPC
			{
				selection = selection3,
				weight = 75 * this.multiplyEquation
			});
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00003998 File Offset: 0x00001B98
		private void PosterSpecial()
		{
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("halls", 84 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("missing", 74 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("zarkmeme", 54 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("dontlikerides", 54 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("cml1", 65 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("cml2", 65 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("cml3", 65 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("cml4", 65 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("cml5", 65 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("cml6", 65 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("xor", 32 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("coloury", 102 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("reflex", 73 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("zacksmacropawns", 43 * this.multiplyEquation));
			this.floor3Posters.Add(DoodooFunctions.CreatePoster("demons", 23 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("today", 46 * this.multiplyEquation));
			this.floor3Posters.Add(DoodooFunctions.CreatePoster("posterized", 11 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("water", 43 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("meganrhythm_byblin", 63 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("icesled", 43 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("heyyou", 51 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("flimflam", 32 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("fwd1", 43 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("fwd2", 43 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("fwd3", 43 * this.multiplyEquation));
			this.floor1Posters.Add(DoodooFunctions.CreatePoster("fwd4", 43 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("nani", 32 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("steamByCheeseDude", 67 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("bb1", 60 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("bb2", 60 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("bb3", 60 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("bb4", 60 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("watching", 43 * this.multiplyEquation));
			this.floor2Posters.Add(DoodooFunctions.CreatePoster("CarmellaPopcorn", 50 * this.multiplyEquation));
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00003DC4 File Offset: 0x00001FC4
		private void TextureSpecial()
		{
			this.f1Walls.Add(DoodooFunctions.CreateHallTexture("Hallways/Wall_Fire", 65 * this.multiplyEquation));
			this.f1Walls.Add(DoodooFunctions.CreateHallTexture("Hallways/Wall_Party", 54 * this.multiplyEquation));
			this.f2Walls.Add(DoodooFunctions.CreateHallTexture("Hallways/Wall_InvertedFace", 46 * this.multiplyEquation));
			this.f2Walls.Add(DoodooFunctions.CreateHallTexture("Hallways/Wall_Jumpman", 56 * this.multiplyEquation));
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003E4E File Offset: 0x0000204E
		private void GenerateCustomFloors()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003E54 File Offset: 0x00002054
		private void AddNPCToLevel(SceneObject floorObject, string name)
		{
			if (this.enabledNPCs[name].Value)
			{
				floorObject.potentialNPCs.Add(this.mod.newNpcs[name]);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003E9C File Offset: 0x0000209C
		private void BenerationFuck(string floorName, int floorNumber, SceneObject sceneObject)
		{
			CustomLevelObject customLevelObject = CustomLevelObjectExtensions.CustomLevelObject(sceneObject);
			List<WeightedStructureWithParameters> list = new List<WeightedStructureWithParameters>();
			List<StructureWithParameters> list2 = new List<StructureWithParameters>();
			List<WeightedItemObject> list3 = new List<WeightedItemObject>();
			List<WeightedPosterObject> list4 = new List<WeightedPosterObject>();
			List<WeightedTexture2D> list5 = new List<WeightedTexture2D>();
			if (this.earlyGameNames.Contains(floorName))
			{
				this.AddNPCToLevel(sceneObject, "Aaron");
				this.AddNPCToLevel(sceneObject, "Sploingy");
				this.AddNPCToLevel(sceneObject, "Terrence");
				this.AddNPCToLevel(sceneObject, "Megan");
				this.AddNPCToLevel(sceneObject, "Scribl");
				this.AddNPCToLevel(sceneObject, "Blooper");
				list3.Add(this.mod.newItems["Grenade"]);
				list3.Add(this.mod.newItems["Minimoob"]);
				list3.Add(this.mod.newItems["Crowbar"]);
				list3.Add(this.mod.newItems["Energized Chip"]);
				if (this.expirementalMode.Value)
				{
					sceneObject.potentialNPCs.Add(this.mod.newNpcs["Mr Crate"]);
					sceneObject.potentialNPCs.Add(this.mod.newNpcs["Nurse Glerp"]);
					list3.Add(this.mod.newItems["Red Crate"]);
					list3.Add(this.mod.newItems["Green Crate"]);
				}
				sceneObject.additionalNPCs++;
				list4.AddRange(this.floor1Posters);
				list5.AddRange(this.f1Walls);
			}
			if (this.midGameNames.Contains(floorName))
			{
				this.AddNPCToLevel(sceneObject, "Plasma Copter");
				this.AddNPCToLevel(sceneObject, "Scintilla");
				if (this.expirementalMode.Value)
				{
					list2.Add(this.forcedBuild["Mystery Lamp"]);
					list3.Add(this.mod.newItems["Yellow Crate"]);
					sceneObject.potentialNPCs.Add(this.mod.newNpcs["Nacho Man"]);
					sceneObject.potentialNPCs.Add(this.mod.newNpcs["Homer"]);
				}
				list4.AddRange(this.floor2Posters);
				list5.AddRange(this.f2Walls);
				list.Add(this.parsnip["Teleporter Door"]);
			}
			if (this.lateGameNames.Contains(floorName))
			{
				if (this.expirementalMode.Value)
				{
					list3.Add(this.mod.newItems["Blue Crate"]);
					sceneObject.potentialNPCs.Add(this.mod.newNpcs["Proxy"]);
				}
				list4.AddRange(this.floor3Posters);
			}
			if (floorName == "END")
			{
				customLevelObject.posterChance += 2f;
				customLevelObject.maxSpecialBuilders += 5;
			}
			list.Add(this.parsnip["Explosive Sign"]);
			customLevelObject.maxSpecialBuilders++;
			customLevelObject.forcedStructures = ObjectFunctions.AddToArray<StructureWithParameters>(list2, customLevelObject.forcedStructures);
			customLevelObject.potentialStructures = ObjectFunctions.AddToArray<WeightedStructureWithParameters>(list, customLevelObject.potentialStructures);
			customLevelObject.potentialItems = ObjectFunctions.AddToArray<WeightedItemObject>(list3, customLevelObject.potentialItems);
			sceneObject.shopItems = ObjectFunctions.AddToArray<WeightedItemObject>(list3, sceneObject.shopItems);
			customLevelObject.posters = ObjectFunctions.AddToArray<WeightedPosterObject>(list4, customLevelObject.posters);
			customLevelObject.hallWallTexs = ObjectFunctions.AddToArray<WeightedTexture2D>(list5, customLevelObject.hallWallTexs);
			Extensions.MarkAsNeverUnload(customLevelObject);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000042A0 File Offset: 0x000024A0
		public static string getImagePath
		{
			get
			{
				return EmptyClass.modInstance.mod.imagePath;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000042C4 File Offset: 0x000024C4
		public static string getAudioPath
		{
			get
			{
				return EmptyClass.modInstance.mod.audioPath;
			}
		}

		// Token: 0x04000001 RID: 1
		public ModContents mod;

		// Token: 0x04000002 RID: 2
		public AssetManager plugin;

		// Token: 0x04000003 RID: 3
		public static EmptyClass modInstance;

		// Token: 0x04000004 RID: 4
		private Dictionary<string, WeightedStructureWithParameters> structuresCOOL = new Dictionary<string, WeightedStructureWithParameters>();

		// Token: 0x04000005 RID: 5
		private ConfigEntry<bool> expirementalMode;

		// Token: 0x04000006 RID: 6
		private ConfigEntry<bool> increasedWeights;

		// Token: 0x04000007 RID: 7
		private Dictionary<string, ConfigEntry<bool>> enabledNPCs = new Dictionary<string, ConfigEntry<bool>>();

		// Token: 0x04000008 RID: 8
		public Dictionary<string, WeightedStructureWithParameters> parsnip = new Dictionary<string, WeightedStructureWithParameters>();

		// Token: 0x04000009 RID: 9
		public Dictionary<string, StructureWithParameters> forcedBuild = new Dictionary<string, StructureWithParameters>();

		// Token: 0x0400000A RID: 10
		private SoundMetadata genericMeta = new SoundMetadata(1, Color.white);

		// Token: 0x0400000B RID: 11
		private List<WeightedPosterObject> floor1Posters = new List<WeightedPosterObject>();

		// Token: 0x0400000C RID: 12
		private List<WeightedPosterObject> floor2Posters = new List<WeightedPosterObject>();

		// Token: 0x0400000D RID: 13
		private List<WeightedPosterObject> floor3Posters = new List<WeightedPosterObject>();

		// Token: 0x0400000E RID: 14
		private List<WeightedTexture2D> f1Walls = new List<WeightedTexture2D>();

		// Token: 0x0400000F RID: 15
		private List<WeightedTexture2D> f2Walls = new List<WeightedTexture2D>();

		// Token: 0x04000010 RID: 16
		private List<WeightedTexture2D> f3Walls = new List<WeightedTexture2D>();

		// Token: 0x04000011 RID: 17
		private List<string> earlyGameNames = new List<string>
		{
			"F1",
			"F2",
			"F3",
			"F4",
			"END",
			"NM"
		};

		// Token: 0x04000012 RID: 18
		private List<string> midGameNames = new List<string>
		{
			"F2",
			"F3",
			"F4",
			"END",
			"NM"
		};

		// Token: 0x04000013 RID: 19
		private List<string> lateGameNames = new List<string>
		{
			"F3",
			"F4",
			"END",
			"NM"
		};

		// Token: 0x04000014 RID: 20
		public static Dictionary<string, SceneObject> levelsCustom = new Dictionary<string, SceneObject>();
	}
}
