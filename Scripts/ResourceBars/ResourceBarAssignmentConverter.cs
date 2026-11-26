using System.Collections.Generic;
using System.Linq;
using HealthBars.Utilities;
using Pug.Conversion;
using UnityEngine;

namespace HealthBars.ResourceBars {
	public class ResourceBarAssignmentConverter : Converter {
		private static readonly HashSet<DataBlockAddress> AlreadyModifiedGraphicalObjects = new();

		public override void Convert(GameObject authoring) {
			if (IsServer || Manager.main.currentSceneHandler == null || !authoring.TryGetComponent<IEntityMonoBehaviourData>(out var entityMonoBehaviourData))
				return;
			
			var objectInfo = entityMonoBehaviourData.ObjectInfo;
			var graphicalObjectRef = objectInfo.prefabInfo.graphicalRef;

			if (!graphicalObjectRef.hasAddress)
				return;

			var entityMono = objectInfo.prefabInfo.GetGraphical()?.GetComponent<EntityMonoBehaviour>();
			if (entityMono == null || entityMono.optionalHealthBar != null || AlreadyModifiedGraphicalObjects.Contains(graphicalObjectRef.address))
				return;

			var resourceIds = Main.Resources.Where(resource => resource.AppliesTo(authoring, entityMono, objectInfo)).OrderBy(resource => resource.DisplayOrder).Select(resource => resource.Id).ToArray();
			if (resourceIds.Length == 0)
				return;
			
			GraphicalObjectUtils.ModifyGraphicalObject(graphicalObjectRef.address, (_, root) => {
				var container = root.AddComponent<ResourceBarContainer>();
				container.resourceIds = resourceIds;
				container.baseOffset = GetBaseOffset(objectInfo.objectID, entityMono);
			});
			AlreadyModifiedGraphicalObjects.Add(graphicalObjectRef.address);
		}
		
		private static readonly Dictionary<ObjectID, Vector3> CreatureSpecificBaseOffsets = new() {
			{ ObjectID.CrystalBigSnail, new Vector3(0f, 0f, -0.75f) },
			{ ObjectID.SmallTentacle, new Vector3(0f, 0f, -0.275f) },
			{ ObjectID.MoldTentacle, new Vector3(0f, 0f, -0.45f) },
			{ ObjectID.Wingling, new Vector3(1f / 16f, 0f, 0.45f) },
			{ ObjectID.LavaButterfly, new Vector3(0f, 0f, 0.45f) },
			{ ObjectID.Larva, new Vector3(0f, 0f, -0.3f) },
			{ ObjectID.VoidLarva, new Vector3(0f, 0f, -0.3f) },
			{ ObjectID.OrbitalTurret, new Vector3(0f, 0f, 0.1f) },
			{ ObjectID.CavelingMerchant, new Vector3(-0.15f, 0f, 0f) },
			{ ObjectID.CrystalMerchant, new Vector3(0f, 0f, 2f / 16f) },
			{ ObjectID.CrabEnemy, new Vector3(0f, 0f, 3f / 16f) },
			{ ObjectID.RobotPatroller, new Vector3(0f, 0f, 3f / 16f) },
			{ ObjectID.AFPestElectric, new Vector3(0f, 0f, -6f / 16f) },
			{ ObjectID.SnarePlant, new Vector3(0f, 0f, -4f / 16f) },
			{ ObjectID.CicadaNymph, new Vector3(0f, 0f, -4f / 16f) },
			{ ObjectID.BatMinion, new Vector3(0f, 0f, 3f / 16f) },
			{ ObjectID.PickaxeMinion, new Vector3(0f, 0f, -2f / 16f) }
		};

		private static Vector3 GetBaseOffset(ObjectID id, EntityMonoBehaviour entityMono) {
			if (CreatureSpecificBaseOffsets.TryGetValue(id, out var offset))
				return offset;

			return entityMono switch {
				WormSegment => new Vector3(0f, 0f, -0.5f),
				BombScarab => new Vector3(0f, 0f, 0.1f),
				OreBoulder => new Vector3(0f, 0f, 10f / 16f),
				_ => Vector3.zero
			};
		}
	}
}