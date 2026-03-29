using System;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using UnityEngine;
using UnityEngine.UI;

namespace ZokuhenModpack
{
	// Token: 0x02000035 RID: 53
	public class DoodooFunctions
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x0000858C File Offset: 0x0000678C
		public static WeightedPosterObject CreatePoster(string name, int weight)
		{
			return new WeightedPosterObject
			{
				selection = ObjectCreators.CreatePosterObject(new Texture2D[]
				{
					AssetLoader.TextureFromFile(EmptyClass.modInstance.mod.imagePath + "/Posters/pst_" + name + ".png")
				}),
				weight = weight
			};
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000085E8 File Offset: 0x000067E8
		public static Canvas CreateCanvas(string name, float width, float height)
		{
			Canvas component = new GameObject(name, new Type[]
			{
				typeof(Canvas),
				typeof(CanvasScaler),
				typeof(GraphicRaycaster),
				typeof(PlaneDistance)
			}).GetComponent<Canvas>();
			component.scaleFactor = 1f;
			component.planeDistance = 2f;
			component.gameObject.layer = 5;
			component.sortingLayerID = 0;
			CanvasScaler component2 = component.gameObject.GetComponent<CanvasScaler>();
			component2.uiScaleMode = 1;
			component2.referenceResolution = new Vector2(width, height);
			return component;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00008694 File Offset: 0x00006894
		public static WeightedTexture2D CreateHallTexture(string name, int weight)
		{
			return new WeightedTexture2D
			{
				selection = AssetLoader.TextureFromFile(EmptyClass.modInstance.mod.imagePath + "/" + name + ".png"),
				weight = weight
			};
		}
	}
}
